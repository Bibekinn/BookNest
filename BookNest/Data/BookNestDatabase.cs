using System.Configuration;
using System.Data.SqlClient;

namespace BookNest.Data
{
    public static class BookNestDatabase
    {
        public static SqlConnection CreateConnection()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["BookNestConnection"];
            if (setting == null)
            {
                throw new ConfigurationErrorsException("Connection string 'BookNestConnection' was not found.");
            }

            return new SqlConnection(setting.ConnectionString);
        }

        public static void EnsureUserProfileSchema()
        {
            const string addColumnsSql = @"
                IF COL_LENGTH('dbo.Users', 'Username') IS NULL
                    ALTER TABLE dbo.Users ADD Username NVARCHAR(50) NULL;

                IF COL_LENGTH('dbo.Users', 'ProfileImageURL') IS NULL
                    ALTER TABLE dbo.Users ADD ProfileImageURL NVARCHAR(500) NULL;";

            const string backfillSql = @"
                UPDATE dbo.Users
                SET Username = NULL
                WHERE Username IS NOT NULL AND LTRIM(RTRIM(Username)) = '';

                UPDATE u
                SET Username = 'user' + CONVERT(NVARCHAR(20), u.UserID)
                FROM dbo.Users u
                WHERE (u.Username IS NULL OR LTRIM(RTRIM(u.Username)) = '')
                  AND NOT EXISTS (
                      SELECT 1
                      FROM dbo.Users existing
                      WHERE existing.Username = 'user' + CONVERT(NVARCHAR(20), u.UserID));

                UPDATE u
                SET Username = 'user' + CONVERT(NVARCHAR(20), u.UserID) + CONVERT(NVARCHAR(20), u.UserID)
                FROM dbo.Users u
                WHERE u.Username IS NULL OR LTRIM(RTRIM(u.Username)) = '';

                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'UX_Users_Username'
                      AND object_id = OBJECT_ID('dbo.Users'))
                BEGIN
                    CREATE UNIQUE INDEX UX_Users_Username
                    ON dbo.Users(Username)
                    WHERE Username IS NOT NULL;
                END";

            using (SqlConnection connection = CreateConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(addColumnsSql, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (SqlCommand command = new SqlCommand(backfillSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
