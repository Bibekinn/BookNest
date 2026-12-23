using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BookNest.Data
{
    public class CategoryRepository
    {
        public List<Category> GetAll()
        {
            const string sql = @"
                SELECT CategoryID, CategoryName, Description
                FROM Categories
                ORDER BY CategoryName";

            List<Category> categories = new List<Category>();
            using (SqlConnection connection = BookNestDatabase.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(MapCategory(reader));
                    }
                }
            }

            return categories;
        }

        public Category GetById(int categoryId)
        {
            const string sql = @"
                SELECT CategoryID, CategoryName, Description
                FROM Categories
                WHERE CategoryID = @CategoryID";

            using (SqlConnection connection = BookNestDatabase.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryId;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapCategory(reader);
                }
            }
        }

        public int Create(string categoryName, string description)
        {
            const string sql = @"
                INSERT INTO Categories (CategoryName, Description)
                VALUES (@CategoryName, @Description);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection connection = BookNestDatabase.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = categoryName.Trim();
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = ToDbValue(description);
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public bool Update(int categoryId, string categoryName, string description)
        {
            const string sql = @"
                UPDATE Categories
                SET CategoryName = @CategoryName,
                    Description = @Description
                WHERE CategoryID = @CategoryID";

            using (SqlConnection connection = BookNestDatabase.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryId;
                command.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = categoryName.Trim();
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = ToDbValue(description);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int categoryId)
        {
            const string sql = "DELETE FROM Categories WHERE CategoryID = @CategoryID";

            using (SqlConnection connection = BookNestDatabase.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryId;
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public int Count()
        {
            const string sql = "SELECT COUNT(*) FROM Categories";

            using (SqlConnection connection = BookNestDatabase.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static Category MapCategory(SqlDataReader reader)
        {
            return new Category
            {
                CategoryID = reader.GetInt32(reader.GetOrdinal("CategoryID")),
                CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Description"))
            };
        }

        private static object ToDbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }
    }
}
