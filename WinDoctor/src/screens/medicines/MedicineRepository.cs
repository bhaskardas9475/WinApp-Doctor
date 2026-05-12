using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using WinDoctor.src.common.database;
using WinDoctor.src.models;

namespace WinDoctor.src.screens.medicines
{
    public class MedicineRepository
    {
        public MedicineRepository()
        {
            DatabaseHelper.Initialize();
        }

        public List<Medicine> GetMedicines(string? searchText = null)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return DatabaseHelper.Query(
                    @"SELECT Id, DrugName, Strength, Timing, Form, DosageInstruction
                      FROM Medicines
                      ORDER BY DrugName;",
                    MapMedicine);
            }

            return DatabaseHelper.Query(
                @"SELECT Id, DrugName, Strength, Timing, Form, DosageInstruction
                  FROM Medicines
                  WHERE DrugName LIKE @SearchText
                  ORDER BY DrugName;",
                MapMedicine,
                new SqliteParameter("@SearchText", $"%{searchText.Trim()}%"));
        }

        public void AddMedicine(Medicine medicine)
        {
            DatabaseHelper.Execute(
                @"INSERT INTO Medicines (DrugName, Strength, Timing, Form, DosageInstruction)
                  VALUES (@DrugName, @Strength, @Timing, @Form, @DosageInstruction);",
                CreateParameters(medicine));
        }

        public void UpdateMedicine(Medicine medicine)
        {
            DatabaseHelper.Execute(
                @"UPDATE Medicines
                  SET DrugName = @DrugName,
                      Strength = @Strength,
                      Timing = @Timing,
                      Form = @Form,
                      DosageInstruction = @DosageInstruction
                  WHERE Id = @Id;",
                CreateParameters(medicine, includeId: true));
        }

        public void DeleteMedicine(long id)
        {
            DatabaseHelper.Execute(
                "DELETE FROM Medicines WHERE Id = @Id;",
                new SqliteParameter("@Id", id));
        }

        private static SqliteParameter[] CreateParameters(Medicine medicine, bool includeId = false)
        {
            var parameters = new List<SqliteParameter>
            {
                new("@DrugName", medicine.DrugName.Trim()),
                new("@Strength", medicine.Strength.Trim()),
                new("@Timing", medicine.Timing),
                new("@Form", medicine.Form),
                new("@DosageInstruction", medicine.DosageInstruction.Trim())
            };

            if (includeId)
            {
                parameters.Add(new SqliteParameter("@Id", medicine.Id));
            }

            return parameters.ToArray();
        }

        private static Medicine MapMedicine(SqliteDataReader reader)
        {
            return new Medicine
            {
                Id = reader.GetInt64(0),
                DrugName = reader.GetString(1),
                Strength = reader.GetString(2),
                Timing = reader.GetString(3),
                Form = reader.GetString(4),
                DosageInstruction = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
            };
        }
    }
}
