
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using BookNest.Data;
using BookNest.Security;

namespace BookNest
{
    public partial class BookDetails : StorefrontPage
    {
        private readonly BookRepository _bookRepository =
            new BookRepository();

        private string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings[
                    "BookNestConnection"].ConnectionString;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBook();
            }
        }

        private void LoadBook()
        {
            int bookId;

            if (!int.TryParse(
                Request.QueryString["id"], out bookId)
                || bookId <= 0)
            {
                ShowNotFound(
                    "Book not found",
                    "The book you are looking for does not exist or has been removed.");
                return;
            }

            Book book;

            try
            {
                book = _bookRepository.GetActiveById(bookId);
            }
            catch (Exception)
            {
                ShowNotFound(
                    "Book unavailable",
                    "We could not load this book right now. Please try again later.");
                return;
            }

            if (book == null)
            {
                ShowNotFound(
                    "Book not found",
                    "The book you are looking for does not exist or has been removed.");
                return;
            }

            Page.Title = book.Title;

            BookDetailPanel.Visible = true;
            NotFoundPanel.Visible = false;

            CoverImage.ImageUrl =
                GetCoverUrl(book.ImageURL);

            CoverImage.AlternateText =
                "Cover for " + book.Title;

            CoverImage.Attributes["onerror"] =
                "this.onerror=null;this.src='" +
                ResolveUrl(
                    BookCoverView.DefaultCoverUrl) + "';";

            BreadcrumbTitleLiteral.Text = book.Title;
            TitleLiteral.Text = book.Title;
            AuthorLiteral.Text = book.Author;

            PriceLiteral.Text =
                GetPrice(book.Price);

            StockLiteral.Text =
                GetStockLabel(book.StockQuantity);

            StockBadge.Attributes["class"] =
                GetStockCssClass(book.StockQuantity);

            CategoryLiteral.Text =
                book.CategoryName;

            CategoryLink.NavigateUrl =
                GetCategoryUrl(book.CategoryID);

            CategoryBrowseLink.NavigateUrl =
                GetCategoryUrl(book.CategoryID);

            DescriptionLiteral.Text =
                string.IsNullOrWhiteSpace(
                    book.Description)
                ? "No description available."
                : book.Description;

            btnAddToCart.Enabled =
                book.StockQuantity > 0;

            btnAddToCart.Text =
                book.StockQuantity > 0
                ? "Add to Cart"
                : "Out of Stock";

            txtQuantity.Enabled =
                book.StockQuantity > 0;

            txtQuantity.Attributes["max"] =
                book.StockQuantity.ToString();

            lblQuantityHint.Text =
                book.StockQuantity > 0
                ? "Available stock: " +
                    book.StockQuantity
                : "This book is currently unavailable.";

            // Review page links
            string reviewsUrl =
                ResolveUrl(
                    "~/BookReviews.aspx?id=" + bookId);

            lnkWriteReview.NavigateUrl = reviewsUrl;
            lnkViewAllReviews.NavigateUrl = reviewsUrl;

            LoadBookReviews(bookId);
        }

        private void LoadBookReviews(int bookId)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    con.Open();

                    // Average rating and total review count
                    const string summaryQuery = @"
                        SELECT
                            COUNT(*) AS ReviewCount,
                            AVG(CAST(Rating AS DECIMAL(5,2)))
                                AS AverageRating
                        FROM Reviews
                        WHERE BookID = @BookID";

                    using (SqlCommand cmd =
                        new SqlCommand(summaryQuery, con))
                    {
                        cmd.Parameters.Add(
                            "@BookID", SqlDbType.Int)
                            .Value = bookId;

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int reviewCount =
                                    Convert.ToInt32(
                                        reader["ReviewCount"]);

                                lblReviewCount.Text =
                                    reviewCount.ToString();

                                if (reviewCount == 0 ||
                                    reader["AverageRating"] ==
                                        DBNull.Value)
                                {
                                    lblAverageRating.Text =
                                        "Not rated yet";
                                }
                                else
                                {
                                    decimal average =
                                        Convert.ToDecimal(
                                            reader["AverageRating"]);

                                    lblAverageRating.Text =
                                        average.ToString("0.0") +
                                        " / 5";
                                }
                            }
                        }
                    }

                    // Latest 5 reviews
                    const string reviewsQuery = @"
                        SELECT TOP (5)
                            u.FullName,
                            r.Rating,
                            r.Comment,
                            r.ReviewDate
                        FROM Reviews r
                        INNER JOIN Users u
                            ON r.UserID = u.UserID
                        WHERE r.BookID = @BookID
                        ORDER BY
                            r.ReviewDate DESC,
                            r.ReviewID DESC";

                    DataTable reviews =
                        new DataTable();

                    using (SqlCommand cmd =
                        new SqlCommand(reviewsQuery, con))
                    {
                        cmd.Parameters.Add(
                            "@BookID", SqlDbType.Int)
                            .Value = bookId;

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(reviews);
                        }
                    }

                    gvBookReviews.DataSource =
                        reviews;

                    gvBookReviews.DataBind();

                    lblReviewsMessage.Text =
                        reviews.Rows.Count == 0
                        ? "No customer reviews yet."
                        : "";
                }
            }
            catch (Exception)
            {
                // Keep book details functional even
                // if reviews cannot be loaded.
                lblAverageRating.Text = "Unavailable";
                lblReviewCount.Text = "0";

                gvBookReviews.Visible = false;

                lblReviewsMessage.Text =
                    "Customer reviews are temporarily unavailable.";
            }
        }

        protected string GetRatingStars(int rating)
        {
            if (rating < 1 || rating > 5)
            {
                return "Not rated";
            }

            return new string('★', rating) +
                   new string('☆', 5 - rating);
        }

        private void ShowNotFound(
            string title, string message)
        {
            NotFoundTitleLiteral.Text = title;
            NotFoundMessageLiteral.Text = message;

            NotFoundPanel.Visible = true;
            BookDetailPanel.Visible = false;

            Page.Title = title;
        }

        protected void btnAddToCart_Click(
            object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect(
                    "~/Login.aspx?ReturnUrl=" +
                    Server.UrlEncode(Request.RawUrl),
                    false);

                Context.ApplicationInstance
                    .CompleteRequest();

                return;
            }

            if (!User.IsInRole("Customer"))
            {
                lblCartMessage.Text =
                    "Only customer accounts can add books to the cart.";
                return;
            }

            int bookId;
            int requestedQuantity;

            if (!int.TryParse(
                Request.QueryString["id"], out bookId)
                || bookId <= 0)
            {
                lblCartMessage.Text =
                    "Invalid book.";
                return;
            }

            if (!int.TryParse(
                txtQuantity.Text,
                out requestedQuantity)
                || requestedQuantity < 1)
            {
                lblCartMessage.Text =
                    "Please enter a valid quantity of at least 1.";
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    con.Open();

                    using (SqlTransaction transaction =
                        con.BeginTransaction(
                            IsolationLevel.Serializable))
                    {
                        try
                        {
                            const string query = @"
                                DECLARE @UserID INT;

                                SELECT @UserID = UserID
                                FROM Users
                                WHERE Email = @Email
                                  AND Role = 'Customer';

                                IF @UserID IS NULL
                                    THROW 50001,
                                        'Customer account not found.', 1;

                                DECLARE @Stock INT;

                                SELECT @Stock = StockQuantity
                                FROM Books WITH (UPDLOCK, HOLDLOCK)
                                WHERE BookID = @BookID
                                 AND IsActive = 1;
                                IF @Stock IS NULL OR @Stock <= 0
                                    THROW 50002,
                                        'Book is out of stock.', 1;

                                DECLARE @CurrentQuantity INT = 0;

                                SELECT
                                    @CurrentQuantity = Quantity
                                FROM CartItems WITH (UPDLOCK, HOLDLOCK)
                                WHERE UserID = @UserID
                                  AND BookID = @BookID;

                                IF @RequestedQuantity >
                                   @Stock - @CurrentQuantity
                                    THROW 50003,
                                        'Requested quantity exceeds available stock.', 1;

                                IF @CurrentQuantity > 0
                                BEGIN

                                    UPDATE CartItems
                                    SET Quantity =
                                        Quantity + @RequestedQuantity
                                    WHERE UserID = @UserID
                                      AND BookID = @BookID;

                                END
                                ELSE
                                BEGIN

                                    INSERT INTO CartItems
                                        (UserID, BookID, Quantity)
                                    VALUES
                                        (@UserID, @BookID,
                                         @RequestedQuantity);

                                END";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    query,
                                    con,
                                    transaction))
                            {
                                cmd.Parameters.Add(
                                    "@Email",
                                    SqlDbType.NVarChar,
                                    150
                                ).Value = User.Identity.Name;

                                cmd.Parameters.Add(
                                    "@BookID",
                                    SqlDbType.Int
                                ).Value = bookId;

                                cmd.Parameters.Add(
                                    "@RequestedQuantity",
                                    SqlDbType.Int
                                ).Value = requestedQuantity;

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                Response.Redirect(
                    "~/Cart.aspx",
                    false);

                Context.ApplicationInstance
                    .CompleteRequest();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50003)
                {
                    lblCartMessage.Text =
                        "Not enough stock available for the selected quantity. " +
                        "Please reduce the quantity or check your cart.";
                }
                else if (ex.Number == 50002)
                {
                    lblCartMessage.Text =
                        "This book is out of stock.";
                }
                else
                {
                    lblCartMessage.Text =
                        "Unable to add this book right now. Please try again.";
                }
            }
            catch (Exception)
            {
                lblCartMessage.Text =
                    "An unexpected error occurred. Please try again.";
            }
        }
    }
}
