
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace BookNest
{
    public partial class BookReviews : Page
    {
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
            int bookId;

            if (!TryGetBookId(out bookId))
            {
                ShowMessage("Invalid book ID.", true);
                pnlBook.Visible = false;
                return;
            }

            pnlReviewForm.Visible =
                User.Identity.IsAuthenticated &&
                User.IsInRole("Customer");

            pnlLoginMessage.Visible =
                !User.Identity.IsAuthenticated;

            if (!IsPostBack)
            {
                LoadBook(bookId);
            }
        }

        private bool TryGetBookId(out int bookId)
        {
            return int.TryParse(
                Request.QueryString["id"],
                out bookId) && bookId > 0;
        }

        private void LoadBook(int bookId)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    con.Open();

                    const string bookQuery = @"
                        SELECT Title
                        FROM Books
                        WHERE BookID = @BookID";

                    using (SqlCommand cmd =
                        new SqlCommand(bookQuery, con))
                    {
                        cmd.Parameters.Add(
                            "@BookID", SqlDbType.Int)
                            .Value = bookId;

                        object title = cmd.ExecuteScalar();

                        if (title == null ||
                            title == DBNull.Value)
                        {
                            pnlBook.Visible = false;
                            ShowMessage(
                                "Book not found.", true);
                            return;
                        }

                        litBookTitle.Text =
                            Convert.ToString(title);
                    }
                }

                pnlBook.Visible = true;

                lnkBookDetails.NavigateUrl =
                    ResolveUrl(
                        "~/BookDetails.aspx?id=" + bookId);

                lnkLogin.NavigateUrl =
                    ResolveUrl(
                        "~/Login.aspx?ReturnUrl=" +
                        HttpUtility.UrlEncode(
                            "~/BookReviews.aspx?id=" + bookId));

                LoadReviews(bookId);
                LoadMyReview(bookId);
            }
            catch (Exception)
            {
                pnlBook.Visible = false;

                ShowMessage(
                    "Unable to load book reviews.",
                    true);
            }
        }

        private void LoadReviews(int bookId)
        {
            DataTable reviews = new DataTable();

            const string query = @"
                SELECT
                    u.FullName,
                    r.Rating,
                    r.Comment,
                    r.ReviewDate
                FROM Reviews r
                INNER JOIN Users u
                    ON r.UserID = u.UserID
                WHERE r.BookID = @BookID
                ORDER BY r.ReviewDate DESC,
                         r.ReviewID DESC";

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            using (SqlCommand cmd =
                new SqlCommand(query, con))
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

            gvReviews.DataSource = reviews;
            gvReviews.DataBind();

            decimal totalRating = 0;

            foreach (DataRow row in reviews.Rows)
            {
                totalRating +=
                    Convert.ToDecimal(row["Rating"]);
            }

            lblReviewCount.Text =
                reviews.Rows.Count.ToString();

            lblAverageRating.Text =
                reviews.Rows.Count == 0
                ? "Not rated yet"
                : (totalRating / reviews.Rows.Count)
                    .ToString("0.0") + " / 5";
        }

        private void LoadMyReview(int bookId)
        {
            if (!User.Identity.IsAuthenticated ||
                !User.IsInRole("Customer"))
            {
                return;
            }

            const string query = @"
                SELECT TOP 1
                    r.Rating,
                    r.Comment
                FROM Reviews r
                INNER JOIN Users u
                    ON r.UserID = u.UserID
                WHERE r.BookID = @BookID
                  AND u.Email = @Email
                  AND u.Role = 'Customer'
                ORDER BY r.ReviewID DESC";

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            using (SqlCommand cmd =
                new SqlCommand(query, con))
            {
                cmd.Parameters.Add(
                    "@BookID", SqlDbType.Int)
                    .Value = bookId;

                cmd.Parameters.Add(
                    "@Email", SqlDbType.NVarChar, 150)
                    .Value = User.Identity.Name;

                con.Open();

                using (SqlDataReader reader =
                    cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ddlRating.SelectedValue =
                            reader["Rating"].ToString();

                        txtComment.Text =
                            Convert.ToString(reader["Comment"]);

                        btnSubmitReview.Text =
                            "Update My Review";
                    }
                    else
                    {
                        btnSubmitReview.Text =
                            "Submit Review";
                    }
                }
            }
        }

        protected void btnSubmitReview_Click(
            object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated ||
                !User.IsInRole("Customer"))
            {
                ShowMessage(
                    "Please log in as a customer.",
                    true);
                return;
            }

            if (!Page.IsValid)
            {
                return;
            }

            int bookId;
            int rating;

            if (!TryGetBookId(out bookId) ||
                !int.TryParse(
                    ddlRating.SelectedValue,
                    out rating) ||
                rating < 1 ||
                rating > 5)
            {
                ShowMessage(
                    "Invalid book or rating.",
                    true);
                return;
            }

            string comment =
                (txtComment.Text ?? string.Empty).Trim();

            if (comment.Length == 0 ||
                comment.Length > 500)
            {
                ShowMessage(
                    "Review must contain 1 to 500 characters.",
                    true);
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
                            int userId = 0;

                            const string userQuery = @"
                                SELECT UserID
                                FROM Users
                                WHERE Email = @Email
                                  AND Role = 'Customer'";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    userQuery,
                                    con,
                                    transaction))
                            {
                                cmd.Parameters.Add(
                                    "@Email",
                                    SqlDbType.NVarChar,
                                    150
                                ).Value = User.Identity.Name;

                                object result =
                                    cmd.ExecuteScalar();

                                if (result != null &&
                                    result != DBNull.Value)
                                {
                                    userId =
                                        Convert.ToInt32(result);
                                }
                            }

                            if (userId <= 0)
                            {
                                throw new InvalidOperationException(
                                    "Customer account not found.");
                            }

                            const string bookQuery = @"
                                SELECT COUNT(*)
                                FROM Books
                                WHERE BookID = @BookID";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    bookQuery,
                                    con,
                                    transaction))
                            {
                                cmd.Parameters.Add(
                                    "@BookID",
                                    SqlDbType.Int
                                ).Value = bookId;

                                int count =
                                    Convert.ToInt32(
                                        cmd.ExecuteScalar());

                                if (count == 0)
                                {
                                    throw new InvalidOperationException(
                                        "Book not found.");
                                }
                            }

                            int reviewId = 0;

                            const string findReviewQuery = @"
                                SELECT TOP 1 ReviewID
                                FROM Reviews WITH (UPDLOCK, HOLDLOCK)
                                WHERE UserID = @UserID
                                  AND BookID = @BookID
                                ORDER BY ReviewID DESC";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    findReviewQuery,
                                    con,
                                    transaction))
                            {
                                cmd.Parameters.Add(
                                    "@UserID",
                                    SqlDbType.Int
                                ).Value = userId;

                                cmd.Parameters.Add(
                                    "@BookID",
                                    SqlDbType.Int
                                ).Value = bookId;

                                object result =
                                    cmd.ExecuteScalar();

                                if (result != null &&
                                    result != DBNull.Value)
                                {
                                    reviewId =
                                        Convert.ToInt32(result);
                                }
                            }

                            if (reviewId > 0)
                            {
                                const string updateQuery = @"
                                    UPDATE Reviews
                                    SET Rating = @Rating,
                                        Comment = @Comment,
                                        ReviewDate = GETDATE()
                                    WHERE ReviewID = @ReviewID
                                      AND UserID = @UserID";

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                        updateQuery,
                                        con,
                                        transaction))
                                {
                                    cmd.Parameters.Add(
                                        "@ReviewID",
                                        SqlDbType.Int
                                    ).Value = reviewId;

                                    cmd.Parameters.Add(
                                        "@UserID",
                                        SqlDbType.Int
                                    ).Value = userId;

                                    cmd.Parameters.Add(
                                        "@Rating",
                                        SqlDbType.Int
                                    ).Value = rating;

                                    cmd.Parameters.Add(
                                        "@Comment",
                                        SqlDbType.NVarChar,
                                        500
                                    ).Value = comment;

                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                const string insertQuery = @"
                                    INSERT INTO Reviews
                                        (
                                            UserID,
                                            BookID,
                                            Rating,
                                            Comment,
                                            ReviewDate
                                        )
                                    VALUES
                                        (
                                            @UserID,
                                            @BookID,
                                            @Rating,
                                            @Comment,
                                            GETDATE()
                                        )";

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                        insertQuery,
                                        con,
                                        transaction))
                                {
                                    cmd.Parameters.Add(
                                        "@UserID",
                                        SqlDbType.Int
                                    ).Value = userId;

                                    cmd.Parameters.Add(
                                        "@BookID",
                                        SqlDbType.Int
                                    ).Value = bookId;

                                    cmd.Parameters.Add(
                                        "@Rating",
                                        SqlDbType.Int
                                    ).Value = rating;

                                    cmd.Parameters.Add(
                                        "@Comment",
                                        SqlDbType.NVarChar,
                                        500
                                    ).Value = comment;

                                    cmd.ExecuteNonQuery();
                                }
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

                LoadBook(bookId);

                ShowMessage(
                    "Your review has been saved successfully.",
                    false);
            }
            catch (InvalidOperationException ex)
            {
                ShowMessage(ex.Message, true);
            }
            catch (Exception)
            {
                ShowMessage(
                    "Unable to save your review. " +
                    "Please try again.",
                    true);
            }
        }

        private void ShowMessage(
            string message,
            bool isError)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass = isError
                ? "alert alert-danger d-block mb-3"
                : "alert alert-success d-block mb-3";
        }
    }
}
