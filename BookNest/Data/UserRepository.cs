using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace BookNest.Data
{
    public class UserRepository
    {
        private static readonly object SchemaLock = new object();
        private static bool _schemaReady;

        public UserRepository()
        {
            EnsureProfileSchema();
        }

        private static string ConnectionString
        {
            get
            {
                ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["BookNestConnection"];
                if (setting == null)
                {
                    throw new ConfigurationErrorsException("Connection string 'BookNestConnection' was not found.");
                }

                return setting.ConnectionString;
            }
        }

        public bool EmailExists(string email)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email.Trim();
                connection.Open();
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        public bool UsernameExists(string username, int excludeUserId)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return false;
            }

            const string sql = @"
                SELECT COUNT(*)
                FROM Users
                WHERE Username = @Username
                  AND UserID <> @UserID";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username.Trim();
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = excludeUserId;
                connection.Open();
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        public UserAccount FindByEmail(string email)
        {
            const string sql = @"
                SELECT UserID, Username, FullName, Email, PasswordHash, Phone, Address, ProfileImageURL, Role, CreatedAt
                FROM Users
                WHERE Email = @Email";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email.Trim();
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapUser(reader);
                }
            }
        }

        public UserAccount FindById(int userId)
        {
            const string sql = @"
                SELECT UserID, Username, FullName, Email, PasswordHash, Phone, Address, ProfileImageURL, Role, CreatedAt
                FROM Users
                WHERE UserID = @UserID";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapUser(reader);
                }
            }
        }

        public int CreateCustomer(string fullName, string email, string passwordHash, string phone, string address, string username = null)
        {
            const string sql = @"
                INSERT INTO Users (Username, FullName, Email, PasswordHash, Phone, Address, Role)
                VALUES (@Username, @FullName, @Email, @PasswordHash, @Phone, @Address, 'Customer');
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            bool generateUsername = string.IsNullOrWhiteSpace(username);
            string requestedUsername = username;

            for (int attempt = 0; attempt < 5; attempt++)
            {
                string chosenUsername = generateUsername
                    ? GenerateUniqueUsername(fullName, email)
                    : requestedUsername.Trim();

                try
                {
                    using (SqlConnection connection = new SqlConnection(ConnectionString))
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = chosenUsername;
                        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName.Trim();
                        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email.Trim();
                        command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
                        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = ToDbValue(phone, 20);
                        command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = ToDbValue(address, 255);

                        connection.Open();
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
                catch (SqlException ex)
                {
                    bool usernameConflict =
                        (ex.Number == 2601 || ex.Number == 2627) &&
                        ex.Message.IndexOf("UX_Users_Username", StringComparison.OrdinalIgnoreCase) >= 0;

                    if (generateUsername && usernameConflict && attempt < 4)
                    {
                        continue;
                    }

                    throw;
                }
            }

            throw new InvalidOperationException("A unique username could not be generated.");
        }

        public bool UpdateProfile(
            int userId,
            string username,
            string fullName,
            string phone,
            string address,
            string profileImageUrl)
        {
            const string sql = @"
                UPDATE Users
                SET Username = @Username,
                    FullName = @FullName,
                    Phone = @Phone,
                    Address = @Address,
                    ProfileImageURL = @ProfileImageURL
                WHERE UserID = @UserID";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username.Trim();
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName.Trim();
                command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = ToDbValue(phone, 20);
                command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = ToDbValue(address, 255);
                command.Parameters.Add("@ProfileImageURL", SqlDbType.NVarChar, 500).Value = ToDbValue(profileImageUrl, 500);
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdatePassword(int userId, string passwordHash)
        {
            const string sql = @"
                UPDATE Users
                SET PasswordHash = @PasswordHash
                WHERE UserID = @UserID";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool IsProfileImagePathInUse(string imagePath, int excludeUserId)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return false;
            }

            const string sql = @"
                SELECT COUNT(*)
                FROM Users
                WHERE ProfileImageURL = @ProfileImageURL
                  AND UserID <> @UserID";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@ProfileImageURL", SqlDbType.NVarChar, 500).Value = imagePath.Trim();
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = excludeUserId;
                connection.Open();
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        private static void EnsureProfileSchema()
        {
            if (_schemaReady)
            {
                return;
            }

            lock (SchemaLock)
            {
                if (_schemaReady)
                {
                    return;
                }

                BookNestDatabase.EnsureUserProfileSchema();
                _schemaReady = true;
            }
        }

        private string GenerateUniqueUsername(string fullName, string email)
        {
            string baseName = BuildUsernameBase(fullName);
            if (baseName.Length < 3)
            {
                baseName = BuildUsernameBase(email);
            }

            if (baseName.Length < 3)
            {
                baseName = "user";
            }

            string candidate = baseName;
            int suffix = 1;
            while (UsernameExists(candidate, 0))
            {
                suffix++;
                string suffixText = suffix.ToString();
                int maxBaseLength = 50 - suffixText.Length;
                string trimmedBase = baseName.Length > maxBaseLength
                    ? baseName.Substring(0, maxBaseLength).TrimEnd('.')
                    : baseName;
                candidate = trimmedBase + suffixText;
            }

            return candidate;
        }

        private static string BuildUsernameBase(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder();
            bool lastWasSeparator = false;

            foreach (char character in value.Trim().ToLowerInvariant())
            {
                bool isLetter = character >= 'a' && character <= 'z';
                bool isDigit = character >= '0' && character <= '9';

                if (isLetter || isDigit)
                {
                    builder.Append(character);
                    lastWasSeparator = false;
                }
                else if (!lastWasSeparator && builder.Length > 0)
                {
                    builder.Append('.');
                    lastWasSeparator = true;
                }
            }

            string result = builder.ToString().Trim('.');
            if (result.Length > 40)
            {
                result = result.Substring(0, 40).TrimEnd('.');
            }

            return result;
        }

        private static UserAccount MapUser(SqlDataReader reader)
        {
            return new UserAccount
            {
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                Username = reader.IsDBNull(reader.GetOrdinal("Username")) ? null : reader.GetString(reader.GetOrdinal("Username")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                ProfileImageURL = reader.IsDBNull(reader.GetOrdinal("ProfileImageURL")) ? null : reader.GetString(reader.GetOrdinal("ProfileImageURL")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            };
        }

        private static object ToDbValue(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DBNull.Value;
            }

            string trimmed = value.Trim();
            if (trimmed.Length > maxLength)
            {
                trimmed = trimmed.Substring(0, maxLength);
            }

            return trimmed;
        }
    }
}
