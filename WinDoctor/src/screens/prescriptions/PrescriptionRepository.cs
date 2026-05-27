using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using WinDoctor.src.common.database;
using WinDoctor.src.models;

namespace WinDoctor.src.screens.prescriptions
{
    public class PrescriptionRepository
    {
        public PrescriptionRepository()
        {
            DatabaseHelper.Initialize();
        }

        public List<PatientLookup> GetPatients(string? searchText = null)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return DatabaseHelper.Query(
                    @"SELECT Id, Name, Mobile
                      FROM Patients
                      ORDER BY Name
                      LIMIT 25;",
                    MapPatientLookup);
            }

            return DatabaseHelper.Query(
                @"SELECT Id, Name, Mobile
                  FROM Patients
                  WHERE Name LIKE @SearchText
                     OR Mobile LIKE @SearchText
                  ORDER BY Name
                  LIMIT 25;",
                MapPatientLookup,
                new SqliteParameter("@SearchText", $"%{searchText.Trim()}%"));
        }

        public PatientLookup? GetPatientById(long patientId)
        {
            var patients = DatabaseHelper.Query(
                @"SELECT Id, Name, Mobile
                  FROM Patients
                  WHERE Id = @Id;",
                MapPatientLookup,
                new SqliteParameter("@Id", patientId));

            return patients.Count > 0 ? patients[0] : null;
        }

        public List<Medicine> GetMedicines(string? searchText = null)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return DatabaseHelper.Query(
                    @"SELECT Id, DrugName, Strength, Timing, Form, DosageInstruction
                      FROM Medicines
                      ORDER BY DrugName, Id DESC
                      LIMIT 25;",
                    MapMedicine);
            }

            return DatabaseHelper.Query(
                @"SELECT Id, DrugName, Strength, Timing, Form, DosageInstruction
                  FROM Medicines
                  WHERE DrugName LIKE @SearchText
                     OR Strength LIKE @SearchText
                     OR Form LIKE @SearchText
                  ORDER BY DrugName, Id DESC
                  LIMIT 25;",
                MapMedicine,
                new SqliteParameter("@SearchText", $"%{searchText.Trim()}%"));
        }

        public List<MedicalTest> GetTests(string? searchText = null)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return DatabaseHelper.Query(
                    @"SELECT Id, TestName, Instruction, Urgency
                      FROM Tests
                      ORDER BY TestName, Id DESC
                      LIMIT 25;",
                    MapMedicalTest);
            }

            return DatabaseHelper.Query(
                @"SELECT Id, TestName, Instruction, Urgency
                  FROM Tests
                  WHERE TestName LIKE @SearchText
                     OR Instruction LIKE @SearchText
                     OR Urgency LIKE @SearchText
                  ORDER BY TestName, Id DESC
                  LIMIT 25;",
                MapMedicalTest,
                new SqliteParameter("@SearchText", $"%{searchText.Trim()}%"));
        }

        public List<Prescription> GetPrescriptions(long? patientIdFilter = null)
        {
            if (!patientIdFilter.HasValue)
            {
                return DatabaseHelper.Query(
                    @"SELECT p.Id,
                             p.PatientId,
                             pa.Name,
                             pa.Mobile,
                             p.BloodPressure,
                             p.Pulse,
                             p.Temperature,
                             p.ChiefComplaints,
                             p.Diagnosis,
                             p.CreatedAt,
                             (SELECT COUNT(*) FROM PrescriptionMedicines pm WHERE pm.PrescriptionId = p.Id),
                             (SELECT COUNT(*) FROM PrescriptionTests pt WHERE pt.PrescriptionId = p.Id)
                      FROM Prescriptions p
                      LEFT JOIN Patients pa ON pa.Id = p.PatientId
                      ORDER BY p.CreatedAt DESC;",
                    MapPrescription);
            }

            return DatabaseHelper.Query(
                @"SELECT p.Id,
                         p.PatientId,
                         pa.Name,
                         pa.Mobile,
                         p.BloodPressure,
                         p.Pulse,
                         p.Temperature,
                         p.ChiefComplaints,
                         p.Diagnosis,
                         p.CreatedAt,
                         (SELECT COUNT(*) FROM PrescriptionMedicines pm WHERE pm.PrescriptionId = p.Id),
                         (SELECT COUNT(*) FROM PrescriptionTests pt WHERE pt.PrescriptionId = p.Id)
                  FROM Prescriptions p
                  LEFT JOIN Patients pa ON pa.Id = p.PatientId
                  WHERE p.PatientId = @PatientId
                  ORDER BY p.CreatedAt DESC;",
                MapPrescription,
                new SqliteParameter("@PatientId", patientIdFilter.Value));
        }

        public PrescriptionDetails? GetPrescriptionDetails(long prescriptionId)
        {
            var headers = DatabaseHelper.Query(
                @"SELECT p.Id, p.PatientId, pa.Name, pa.Mobile, p.BloodPressure, p.Pulse, p.Temperature, p.ChiefComplaints, p.Diagnosis, p.CreatedAt
                  FROM Prescriptions p
                  LEFT JOIN Patients pa ON pa.Id = p.PatientId
                  WHERE p.Id = @Id;",
                reader => new Prescription
                {
                    Id = reader.GetInt64(0),
                    PatientId = reader.IsDBNull(1) ? 0 : reader.GetInt64(1),
                    PatientName = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    PatientMobile = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    BloodPressure = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                    Pulse = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    Temperature = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                    ChiefComplaints = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                    Diagnosis = reader.IsDBNull(8) ? string.Empty : reader.GetString(8),
                    CreatedAt = DateTimeOffset.Parse(reader.GetString(9))
                },
                new SqliteParameter("@Id", prescriptionId));

            if (headers.Count == 0)
            {
                return null;
            }

            var medicines = DatabaseHelper.Query(
                @"SELECT pm.MedicineId,
                         COALESCE(m.DrugName, pm.MedicineName) AS MedicineName,
                         COALESCE(m.Strength, '') AS Strength,
                         COALESCE(m.Timing, '') AS Timing,
                         COALESCE(m.Form, '') AS Form,
                         COALESCE(m.DosageInstruction, '') AS DosageInstruction,
                         COALESCE(pm.Comments, '') AS Comments
                  FROM PrescriptionMedicines pm
                  LEFT JOIN Medicines m ON m.Id = pm.MedicineId
                  WHERE pm.PrescriptionId = @PrescriptionId;",
                reader => new PrescriptionMedicineLine
                {
                    MedicineId = reader.IsDBNull(0) ? null : reader.GetInt64(0),
                    MedicineName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                    Strength = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Timing = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    Form = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                    DosageInstruction = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    Comments = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
                },
                new SqliteParameter("@PrescriptionId", prescriptionId));

            var tests = DatabaseHelper.Query(
                @"SELECT pt.TestId,
                         COALESCE(t.TestName, pt.TestName) AS TestName,
                         COALESCE(t.Instruction, '') AS Instruction,
                         COALESCE(t.Urgency, '') AS Urgency,
                         COALESCE(pt.Comments, '') AS Comments
                  FROM PrescriptionTests pt
                  LEFT JOIN Tests t ON t.Id = pt.TestId
                  WHERE pt.PrescriptionId = @PrescriptionId;",
                reader => new PrescriptionTestLine
                {
                    TestId = reader.IsDBNull(0) ? null : reader.GetInt64(0),
                    TestName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                    Instruction = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Urgency = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    Comments = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                },
                new SqliteParameter("@PrescriptionId", prescriptionId));

            return new PrescriptionDetails
            {
                Header = headers[0],
                Medicines = medicines,
                Tests = tests
            };
        }

        public void AddPrescription(PrescriptionDetails details)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText =
                @"INSERT INTO Prescriptions (PatientId, PatientName, BloodPressure, Pulse, Temperature, ChiefComplaints, Diagnosis, CreatedAt)
                  VALUES (@PatientId, @PatientName, @BloodPressure, @Pulse, @Temperature, @ChiefComplaints, @Diagnosis, @CreatedAt);";
            command.Parameters.Add(new SqliteParameter("@PatientId", details.Header.PatientId));
            command.Parameters.Add(new SqliteParameter("@PatientName", details.Header.PatientName.Trim()));
            command.Parameters.Add(new SqliteParameter("@BloodPressure", details.Header.BloodPressure.Trim()));
            command.Parameters.Add(new SqliteParameter("@Pulse", details.Header.Pulse.Trim()));
            command.Parameters.Add(new SqliteParameter("@Temperature", details.Header.Temperature.Trim()));
            command.Parameters.Add(new SqliteParameter("@ChiefComplaints", details.Header.ChiefComplaints.Trim()));
            command.Parameters.Add(new SqliteParameter("@Diagnosis", details.Header.Diagnosis.Trim()));
            command.Parameters.Add(new SqliteParameter("@CreatedAt", details.Header.CreatedAt.ToString("O")));
            command.ExecuteNonQuery();

            command.Parameters.Clear();
            command.CommandText = "SELECT last_insert_rowid();";
            var prescriptionId = Convert.ToInt64(command.ExecuteScalar());

            InsertChildRows(command, prescriptionId, details.Medicines, details.Tests);
            transaction.Commit();
        }

        public void UpdatePrescription(PrescriptionDetails details)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText =
                @"UPDATE Prescriptions
                  SET PatientId = @PatientId,
                      PatientName = @PatientName,
                      BloodPressure = @BloodPressure,
                      Pulse = @Pulse,
                      Temperature = @Temperature,
                      ChiefComplaints = @ChiefComplaints,
                      Diagnosis = @Diagnosis
                  WHERE Id = @Id;";
            command.Parameters.Add(new SqliteParameter("@PatientId", details.Header.PatientId));
            command.Parameters.Add(new SqliteParameter("@PatientName", details.Header.PatientName.Trim()));
            command.Parameters.Add(new SqliteParameter("@BloodPressure", details.Header.BloodPressure.Trim()));
            command.Parameters.Add(new SqliteParameter("@Pulse", details.Header.Pulse.Trim()));
            command.Parameters.Add(new SqliteParameter("@Temperature", details.Header.Temperature.Trim()));
            command.Parameters.Add(new SqliteParameter("@ChiefComplaints", details.Header.ChiefComplaints.Trim()));
            command.Parameters.Add(new SqliteParameter("@Diagnosis", details.Header.Diagnosis.Trim()));
            command.Parameters.Add(new SqliteParameter("@Id", details.Header.Id));
            command.ExecuteNonQuery();

            command.Parameters.Clear();
            command.CommandText = "DELETE FROM PrescriptionMedicines WHERE PrescriptionId = @PrescriptionId;";
            command.Parameters.Add(new SqliteParameter("@PrescriptionId", details.Header.Id));
            command.ExecuteNonQuery();

            command.Parameters.Clear();
            command.CommandText = "DELETE FROM PrescriptionTests WHERE PrescriptionId = @PrescriptionId;";
            command.Parameters.Add(new SqliteParameter("@PrescriptionId", details.Header.Id));
            command.ExecuteNonQuery();

            InsertChildRows(command, details.Header.Id, details.Medicines, details.Tests);
            transaction.Commit();
        }

        public void DeletePrescription(long id)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = "DELETE FROM PrescriptionMedicines WHERE PrescriptionId = @PrescriptionId;";
            command.Parameters.Add(new SqliteParameter("@PrescriptionId", id));
            command.ExecuteNonQuery();

            command.Parameters.Clear();
            command.CommandText = "DELETE FROM PrescriptionTests WHERE PrescriptionId = @PrescriptionId;";
            command.Parameters.Add(new SqliteParameter("@PrescriptionId", id));
            command.ExecuteNonQuery();

            command.Parameters.Clear();
            command.CommandText = "DELETE FROM Prescriptions WHERE Id = @Id;";
            command.Parameters.Add(new SqliteParameter("@Id", id));
            command.ExecuteNonQuery();

            transaction.Commit();
        }

        private static void InsertChildRows(
            SqliteCommand command,
            long prescriptionId,
            List<PrescriptionMedicineLine> medicines,
            List<PrescriptionTestLine> tests)
        {
            foreach (var medicine in medicines)
            {
                command.Parameters.Clear();
                command.CommandText =
                    @"INSERT INTO PrescriptionMedicines (PrescriptionId, MedicineId, MedicineName, Comments)
                      VALUES (@PrescriptionId, @MedicineId, @MedicineName, @Comments);";
                var resolvedMedicine = ResolveMedicineByLine(medicine);
                command.Parameters.Add(new SqliteParameter("@PrescriptionId", prescriptionId));
                command.Parameters.Add(new SqliteParameter("@MedicineId", (object?)resolvedMedicine?.Id ?? DBNull.Value));
                command.Parameters.Add(new SqliteParameter("@MedicineName", (resolvedMedicine?.DrugName ?? medicine.MedicineName).Trim()));
                command.Parameters.Add(new SqliteParameter("@Comments", medicine.Comments.Trim()));
                command.ExecuteNonQuery();
            }

            foreach (var test in tests)
            {
                command.Parameters.Clear();
                command.CommandText =
                    @"INSERT INTO PrescriptionTests (PrescriptionId, TestId, TestName, Comments)
                      VALUES (@PrescriptionId, @TestId, @TestName, @Comments);";
                var resolvedTest = ResolveTestByLine(test);
                command.Parameters.Add(new SqliteParameter("@PrescriptionId", prescriptionId));
                command.Parameters.Add(new SqliteParameter("@TestId", (object?)resolvedTest?.Id ?? DBNull.Value));
                command.Parameters.Add(new SqliteParameter("@TestName", (resolvedTest?.TestName ?? test.TestName).Trim()));
                command.Parameters.Add(new SqliteParameter("@Comments", test.Comments.Trim()));
                command.ExecuteNonQuery();
            }
        }

        private static Medicine? ResolveMedicineByLine(PrescriptionMedicineLine line)
        {
            if (line.MedicineId.HasValue)
            {
                var byId = DatabaseHelper.Query(
                    @"SELECT Id, DrugName, Strength, Timing, Form, DosageInstruction
                      FROM Medicines
                      WHERE Id = @Id
                      LIMIT 1;",
                    MapMedicine,
                    new SqliteParameter("@Id", line.MedicineId.Value));

                if (byId.Count > 0)
                {
                    return byId[0];
                }
            }

            if (string.IsNullOrWhiteSpace(line.MedicineName))
            {
                return null;
            }

            var byName = DatabaseHelper.Query(
                @"SELECT Id, DrugName, Strength, Timing, Form, DosageInstruction
                  FROM Medicines
                  WHERE lower(trim(DrugName)) = lower(trim(@DrugName))
                  ORDER BY Id DESC
                  LIMIT 1;",
                MapMedicine,
                new SqliteParameter("@DrugName", line.MedicineName.Trim()));

            return byName.Count > 0 ? byName[0] : null;
        }

        private static MedicalTest? ResolveTestByLine(PrescriptionTestLine line)
        {
            if (line.TestId.HasValue)
            {
                var byId = DatabaseHelper.Query(
                    @"SELECT Id, TestName, Instruction, Urgency
                      FROM Tests
                      WHERE Id = @Id
                      LIMIT 1;",
                    MapMedicalTest,
                    new SqliteParameter("@Id", line.TestId.Value));

                if (byId.Count > 0)
                {
                    return byId[0];
                }
            }

            if (string.IsNullOrWhiteSpace(line.TestName))
            {
                return null;
            }

            var byName = DatabaseHelper.Query(
                @"SELECT Id, TestName, Instruction, Urgency
                  FROM Tests
                  WHERE lower(trim(TestName)) = lower(trim(@TestName))
                  ORDER BY Id DESC
                  LIMIT 1;",
                MapMedicalTest,
                new SqliteParameter("@TestName", line.TestName.Trim()));

            return byName.Count > 0 ? byName[0] : null;
        }

        private static PatientLookup MapPatientLookup(SqliteDataReader reader)
        {
            return new PatientLookup
            {
                Id = reader.GetInt64(0),
                Name = reader.GetString(1),
                Mobile = reader.GetString(2)
            };
        }

        private static Prescription MapPrescription(SqliteDataReader reader)
        {
            return new Prescription
            {
                Id = reader.GetInt64(0),
                PatientId = reader.IsDBNull(1) ? 0 : reader.GetInt64(1),
                PatientName = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                PatientMobile = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                BloodPressure = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                Pulse = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                Temperature = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                ChiefComplaints = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                Diagnosis = reader.IsDBNull(8) ? string.Empty : reader.GetString(8),
                CreatedAt = DateTimeOffset.Parse(reader.GetString(9)),
                MedicinesCount = reader.GetInt32(10),
                TestsCount = reader.GetInt32(11)
            };
        }

        private static Medicine MapMedicine(SqliteDataReader reader)
        {
            return new Medicine
            {
                Id = reader.GetInt64(0),
                DrugName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                Strength = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Timing = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                Form = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                DosageInstruction = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
            };
        }

        private static MedicalTest MapMedicalTest(SqliteDataReader reader)
        {
            return new MedicalTest
            {
                Id = reader.GetInt64(0),
                TestName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                Instruction = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Urgency = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
            };
        }
    }
}
