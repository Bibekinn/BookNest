
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BookNest.Data
{
    public class BookRepository
    {
        // All books, including archived books.
        // Used by the Admin management page.
        public List<Book> GetAll()
        {
            const string sql = @"
                SELECT b.BookID, b.CategoryID, c.CategoryName,
                       b.Title, b.Author, b.Description,
                       b.Price, b.StockQuantity, b.ImageURL,
                       b.IsActive
                FROM Books b
                INNER JOIN Categories c
                    ON c.CategoryID = b.CategoryID
                ORDER BY b.BookID DESC";

            List<Book> books = new List<Book>();

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader =
                    command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(MapBook(reader));
                    }
                }
            }

            return books;
        }

        // Admin can retrieve archived books for editing.
        public Book GetById(int bookId)
        {
            const string sql = @"
                SELECT b.BookID, b.CategoryID, c.CategoryName,
                       b.Title, b.Author, b.Description,
                       b.Price, b.StockQuantity, b.ImageURL,
                       b.IsActive
                FROM Books b
                INNER JOIN Categories c
                    ON c.CategoryID = b.CategoryID
                WHERE b.BookID = @BookID";

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@BookID", SqlDbType.Int).Value = bookId;

                connection.Open();

                using (SqlDataReader reader =
                    command.ExecuteReader(
                        CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapBook(reader);
                }
            }
        }

        // Public-facing book details must only show
        // active books.
        public Book GetActiveById(int bookId)
        {
            const string sql = @"
                SELECT b.BookID, b.CategoryID, c.CategoryName,
                       b.Title, b.Author, b.Description,
                       b.Price, b.StockQuantity, b.ImageURL,
                       b.IsActive
                FROM Books b
                INNER JOIN Categories c
                    ON c.CategoryID = b.CategoryID
                WHERE b.BookID = @BookID
                  AND b.IsActive = 1";

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@BookID", SqlDbType.Int).Value = bookId;

                connection.Open();

                using (SqlDataReader reader =
                    command.ExecuteReader(
                        CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapBook(reader);
                }
            }
        }

        // Homepage featured books: active only.
        public List<Book> GetFeatured(int count)
        {
            const string sql = @"
                SELECT TOP (@Count)
                       b.BookID, b.CategoryID, c.CategoryName,
                       b.Title, b.Author, b.Description,
                       b.Price, b.StockQuantity, b.ImageURL,
                       b.IsActive
                FROM Books b
                INNER JOIN Categories c
                    ON c.CategoryID = b.CategoryID
                WHERE b.IsActive = 1
                ORDER BY b.BookID DESC";

            List<Book> books = new List<Book>();

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@Count", SqlDbType.Int).Value =
                    Math.Max(0, count);

                connection.Open();

                using (SqlDataReader reader =
                    command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(MapBook(reader));
                    }
                }
            }

            return books;
        }

        // Public catalog search: active books only.
        public List<Book> Search(
            string searchTerm, int? categoryId)
        {
            const string sql = @"
                SELECT b.BookID, b.CategoryID, c.CategoryName,
                       b.Title, b.Author, b.Description,
                       b.Price, b.StockQuantity, b.ImageURL,
                       b.IsActive
                FROM Books b
                INNER JOIN Categories c
                    ON c.CategoryID = b.CategoryID
                WHERE b.IsActive = 1
                  AND (@CategoryID IS NULL
                       OR b.CategoryID = @CategoryID)
                  AND (@SearchPattern IS NULL
                       OR b.Title LIKE @SearchPattern ESCAPE '\'
                       OR b.Author LIKE @SearchPattern ESCAPE '\')
                ORDER BY b.Title, b.BookID DESC";

            List<Book> books = new List<Book>();

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@CategoryID", SqlDbType.Int).Value =
                    categoryId.HasValue && categoryId.Value > 0
                    ? (object)categoryId.Value
                    : DBNull.Value;

                string searchPattern =
                    BuildSearchPattern(searchTerm);

                command.Parameters.Add(
                    "@SearchPattern",
                    SqlDbType.NVarChar, 202).Value =
                    searchPattern == null
                    ? (object)DBNull.Value
                    : searchPattern;

                connection.Open();

                using (SqlDataReader reader =
                    command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(MapBook(reader));
                    }
                }
            }

            return books;
        }

        // New books are active by default because
        // the database column has DEFAULT (1).
        public int Create(Book book)
        {
            const string sql = @"
                INSERT INTO Books
                    (CategoryID, Title, Author, Description,
                     Price, StockQuantity, ImageURL)
                VALUES
                    (@CategoryID, @Title, @Author,
                     @Description, @Price,
                     @StockQuantity, @ImageURL);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                AddBookParameters(command, book);

                connection.Open();

                return Convert.ToInt32(
                    command.ExecuteScalar());
            }
        }

        // Editing a book does not change
        // its archived/active status.
        public bool Update(Book book)
        {
            const string sql = @"
                UPDATE Books
                SET CategoryID = @CategoryID,
                    Title = @Title,
                    Author = @Author,
                    Description = @Description,
                    Price = @Price,
                    StockQuantity = @StockQuantity,
                    ImageURL = @ImageURL
                WHERE BookID = @BookID";

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                AddBookParameters(command, book);

                command.Parameters.Add(
                    "@BookID", SqlDbType.Int).Value =
                    book.BookID;

                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        // Archive or restore a book.
        public bool SetActive(int bookId, bool isActive)
        {
            const string sql = @"
                UPDATE Books
                SET IsActive = @IsActive
                WHERE BookID = @BookID";

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@BookID", SqlDbType.Int).Value =
                    bookId;

                command.Parameters.Add(
                    "@IsActive", SqlDbType.Bit).Value =
                    isActive;

                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        // Compatibility with the existing Admin Delete
        // handler. This now archives instead of deleting.
        public bool Delete(int bookId)
        {
            return SetActive(bookId, false);
        }

        // Count only active books for the dashboard.
        public int Count()
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM Books
                WHERE IsActive = 1";

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                connection.Open();

                return Convert.ToInt32(
                    command.ExecuteScalar());
            }
        }

        public bool IsImagePathInUse(
            string imagePath, int excludeBookId)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return false;
            }

            const string sql = @"
                SELECT COUNT(*)
                FROM Books
                WHERE ImageURL = @ImageURL
                  AND BookID <> @BookID";

            using (SqlConnection connection =
                BookNestDatabase.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@ImageURL", SqlDbType.NVarChar, 500)
                    .Value = imagePath.Trim();

                command.Parameters.Add(
                    "@BookID", SqlDbType.Int)
                    .Value = excludeBookId;

                connection.Open();

                return Convert.ToInt32(
                    command.ExecuteScalar()) > 0;
            }
        }

        private static void AddBookParameters(
            SqlCommand command, Book book)
        {
            command.Parameters.Add(
                "@CategoryID", SqlDbType.Int)
                .Value = book.CategoryID;

            command.Parameters.Add(
                "@Title", SqlDbType.NVarChar, 200)
                .Value = book.Title.Trim();

            command.Parameters.Add(
                "@Author", SqlDbType.NVarChar, 150)
                .Value = book.Author.Trim();

            command.Parameters.Add(
                "@Description", SqlDbType.NVarChar, -1)
                .Value = ToDbValue(book.Description);

            command.Parameters.Add(
                "@Price", SqlDbType.Decimal)
                .Value = book.Price;

            command.Parameters["@Price"].Precision = 10;
            command.Parameters["@Price"].Scale = 2;

            command.Parameters.Add(
                "@StockQuantity", SqlDbType.Int)
                .Value = book.StockQuantity;

            command.Parameters.Add(
                "@ImageURL", SqlDbType.NVarChar, 500)
                .Value = ToDbValue(book.ImageURL);
        }

        private static Book MapBook(
            SqlDataReader reader)
        {
            return new Book
            {
                BookID = reader.GetInt32(
                    reader.GetOrdinal("BookID")),

                CategoryID = reader.GetInt32(
                    reader.GetOrdinal("CategoryID")),

                CategoryName = reader.GetString(
                    reader.GetOrdinal("CategoryName")),

                Title = reader.GetString(
                    reader.GetOrdinal("Title")),

                Author = reader.GetString(
                    reader.GetOrdinal("Author")),

                Description =
                    reader.IsDBNull(
                        reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(
                        reader.GetOrdinal("Description")),

                Price = reader.GetDecimal(
                    reader.GetOrdinal("Price")),

                StockQuantity = reader.GetInt32(
                    reader.GetOrdinal("StockQuantity")),

                ImageURL =
                    reader.IsDBNull(
                        reader.GetOrdinal("ImageURL"))
                    ? null
                    : reader.GetString(
                        reader.GetOrdinal("ImageURL")),

                IsActive = reader.GetBoolean(
                    reader.GetOrdinal("IsActive"))
            };
        }

        private static string BuildSearchPattern(
            string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return null;
            }

            string value = searchTerm.Trim();

            if (value.Length > 100)
            {
                value = value.Substring(0, 100);
            }

            value = value
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

            return "%" + value + "%";
        }

        private static object ToDbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value.Trim();
        }
    }
}
