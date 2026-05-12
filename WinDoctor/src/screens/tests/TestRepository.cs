using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using WinDoctor.src.common.database;
using WinDoctor.src.models;

namespace WinDoctor.src.screens.tests
{
    public class TestRepository
    {
        public TestRepository()
        {
            DatabaseHelper.Initialize();
        }

        public List<MedicalTest> GetTests(string? searchText = null)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return DatabaseHelper.Query(
                    @"SELECT Id, TestName, Instruction, Urgency
                      FROM Tests
                      ORDER BY TestName;",
                    MapTest);
            }

            return DatabaseHelper.Query(
                @"SELECT Id, TestName, Instruction, Urgency
                  FROM Tests
                  WHERE TestName LIKE @SearchText
                  ORDER BY TestName;",
                MapTest,
                new SqliteParameter("@SearchText", $"%{searchText.Trim()}%"));
        }

        public void AddTest(MedicalTest medicalTest)
        {
            DatabaseHelper.Execute(
                @"INSERT INTO Tests (TestName, Instruction, Urgency)
                  VALUES (@TestName, @Instruction, @Urgency);",
                CreateParameters(medicalTest));
        }

        public void UpdateTest(MedicalTest medicalTest)
        {
            DatabaseHelper.Execute(
                @"UPDATE Tests
                  SET TestName = @TestName,
                      Instruction = @Instruction,
                      Urgency = @Urgency
                  WHERE Id = @Id;",
                CreateParameters(medicalTest, includeId: true));
        }

        public void DeleteTest(long id)
        {
            DatabaseHelper.Execute(
                "DELETE FROM Tests WHERE Id = @Id;",
                new SqliteParameter("@Id", id));
        }

        private static SqliteParameter[] CreateParameters(MedicalTest medicalTest, bool includeId = false)
        {
            var parameters = new List<SqliteParameter>
            {
                new("@TestName", medicalTest.TestName.Trim()),
                new("@Instruction", medicalTest.Instruction.Trim()),
                new("@Urgency", medicalTest.Urgency)
            };

            if (includeId)
            {
                parameters.Add(new SqliteParameter("@Id", medicalTest.Id));
            }

            return parameters.ToArray();
        }

        private static MedicalTest MapTest(SqliteDataReader reader)
        {
            return new MedicalTest
            {
                Id = reader.GetInt64(0),
                TestName = reader.GetString(1),
                Instruction = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Urgency = reader.GetString(3)
            };
        }
    }
}
