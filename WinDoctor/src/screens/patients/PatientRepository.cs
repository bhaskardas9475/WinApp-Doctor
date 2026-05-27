using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using WinDoctor.src.common.database;
using WinDoctor.src.models;

namespace WinDoctor.src.screens.patients
{
    public class PatientRepository
    {
        public PatientRepository()
        {
            DatabaseHelper.Initialize();
        }

        public List<Patient> GetPatients(string? searchText = null)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return DatabaseHelper.Query(
                    @"SELECT Id, Name, Mobile, Gender, Dob, WeightKg, KnownAllergies, Comments
                      FROM Patients
                      ORDER BY Name;",
                    MapPatient);
            }

            return DatabaseHelper.Query(
                @"SELECT Id, Name, Mobile, Gender, Dob, WeightKg, KnownAllergies, Comments
                  FROM Patients
                  WHERE Name LIKE @SearchText
                  ORDER BY Name;",
                MapPatient,
                new SqliteParameter("@SearchText", $"%{searchText.Trim()}%"));
        }

        public void AddPatient(Patient patient)
        {
            DatabaseHelper.Execute(
                @"INSERT INTO Patients (Name, Mobile, Gender, Dob, WeightKg, KnownAllergies, Comments)
                  VALUES (@Name, @Mobile, @Gender, @Dob, @WeightKg, @KnownAllergies, @Comments);",
                CreateParameters(patient));
        }

        public void UpdatePatient(Patient patient)
        {
            DatabaseHelper.Execute(
                @"UPDATE Patients
                  SET Name = @Name,
                      Mobile = @Mobile,
                      Gender = @Gender,
                      Dob = @Dob,
                      WeightKg = @WeightKg,
                      KnownAllergies = @KnownAllergies,
                      Comments = @Comments
                  WHERE Id = @Id;",
                CreateParameters(patient, includeId: true));
        }

        public void DeletePatient(long id)
        {
            DatabaseHelper.Execute(
                "DELETE FROM Patients WHERE Id = @Id;",
                new SqliteParameter("@Id", id));
        }

        public bool ExistsByNameAndMobile(string name, string mobile, long? excludeId = null)
        {
            var sql =
                @"SELECT COUNT(1)
                  FROM Patients
                  WHERE LOWER(TRIM(Name)) = LOWER(TRIM(@Name))
                    AND TRIM(Mobile) = TRIM(@Mobile)";

            var parameters = new List<SqliteParameter>
            {
                new("@Name", name),
                new("@Mobile", mobile)
            };

            if (excludeId.HasValue)
            {
                sql += " AND Id <> @ExcludeId";
                parameters.Add(new SqliteParameter("@ExcludeId", excludeId.Value));
            }

            var count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, [.. parameters]) ?? 0);
            return count > 0;
        }

        private static SqliteParameter[] CreateParameters(Patient patient, bool includeId = false)
        {
            var parameters = new List<SqliteParameter>
            {
                new("@Name", patient.Name.Trim()),
                new("@Mobile", patient.Mobile.Trim()),
                new("@Gender", patient.Gender),
                new("@Dob", patient.Dob.ToString("O")),
                new("@WeightKg", patient.WeightKg),
                new("@KnownAllergies", patient.KnownAllergies.Trim()),
                new("@Comments", patient.Comments.Trim())
            };

            if (includeId)
            {
                parameters.Add(new SqliteParameter("@Id", patient.Id));
            }

            return parameters.ToArray();
        }

        private static Patient MapPatient(SqliteDataReader reader)
        {
            return new Patient
            {
                Id = reader.GetInt64(0),
                Name = reader.GetString(1),
                Mobile = reader.GetString(2),
                Gender = reader.GetString(3),
                Dob = DateTimeOffset.Parse(reader.GetString(4)),
                WeightKg = reader.GetDouble(5),
                KnownAllergies = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                Comments = reader.IsDBNull(7) ? string.Empty : reader.GetString(7)
            };
        }
    }
}
