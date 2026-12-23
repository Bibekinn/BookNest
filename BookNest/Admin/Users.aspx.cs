
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookNest.Admin
{
    public partial class Users : Page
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
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect(
                    "~/Login.aspx?ReturnUrl=" +
                    HttpUtility.UrlEncode(Request.RawUrl),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!User.IsInRole("Admin"))
            {
                Response.StatusCode = 403;
                Response.TrySkipIisCustomErrors = true;

                gvUsers.Visible = false;
                ShowMessage("Access denied.", true);
                return;
            }

            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            try
            {
                DataTable customers = new DataTable();

                const string query = @"
                    SELECT
                        UserID,
                        FullName,
                        Username,
                        Email,
                        Phone,
                        Address,
                        CreatedAt
                    FROM Users
                    WHERE Role = 'Customer'
                    ORDER BY UserID DESC";

                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd))
                {
                    adapter.Fill(customers);
                }

                gvUsers.DataSource = customers;
                gvUsers.DataBind();
                gvUsers.Visible = true;
            }
            catch (Exception)
            {
                gvUsers.Visible = false;

                ShowMessage(
                    "Unable to load customer accounts.",
                    true);
            }
        }

        protected void gvUsers_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            gvUsers.EditIndex = e.NewEditIndex;
            LoadUsers();
        }

        protected void gvUsers_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            gvUsers.EditIndex = -1;
            LoadUsers();
        }

        protected void gvUsers_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            if (!User.Identity.IsAuthenticated ||
                !User.IsInRole("Admin"))
            {
                return;
            }

            int userId = Convert.ToInt32(
                gvUsers.DataKeys[e.RowIndex].Value);

            GridViewRow row = gvUsers.Rows[e.RowIndex];

            TextBox txtName =
                row.FindControl("txtEditName") as TextBox;

            TextBox txtUsername =
                row.FindControl("txtEditUsername") as TextBox;

            TextBox txtPhone =
                row.FindControl("txtEditPhone") as TextBox;

            TextBox txtAddress =
                row.FindControl("txtEditAddress") as TextBox;

            if (txtName == null ||
                txtUsername == null ||
                txtPhone == null ||
                txtAddress == null)
            {
                ShowMessage(
                    "Unable to read customer details.",
                    true);
                return;
            }

            string fullName = txtName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (fullName.Length == 0 ||
                fullName.Length > 100)
            {
                ShowMessage(
                    "Full name must be 1 to 100 characters.",
                    true);
                return;
            }

            // Same username validation as Profile.aspx.cs
            if (!Regex.IsMatch(
                username,
                @"\A[A-Za-z0-9][A-Za-z0-9._ -]{1,48}[A-Za-z0-9]\z"))
            {
                ShowMessage(
                    "Username must be 3-50 characters. " +
                    "Use letters, numbers, spaces, dots, " +
                    "underscores or hyphens. It must start " +
                    "and end with a letter or number.",
                    true);
                return;
            }

            // Same phone validation as Profile.aspx.cs
            if (phone.Length > 20 ||
                (phone.Length > 0 &&
                 !Regex.IsMatch(
                     phone,
                     @"\A[0-9+\-\s()]{7,20}\z")))
            {
                ShowMessage(
                    "Please enter a valid phone number.",
                    true);
                return;
            }

            if (address.Length > 255)
            {
                ShowMessage(
                    "Address must be 255 characters or fewer.",
                    true);
                return;
            }

            try
            {
                const string query = @"
                    UPDATE Users
                    SET
                        FullName = @FullName,
                        Username = @Username,
                        Phone = @Phone,
                        Address = @Address
                    WHERE UserID = @UserID
                      AND Role = 'Customer'
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM Users
                          WHERE Username = @Username
                            AND UserID <> @UserID
                      )";

                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@UserID", SqlDbType.Int)
                        .Value = userId;

                    cmd.Parameters.Add(
                        "@FullName", SqlDbType.NVarChar, 100)
                        .Value = fullName;

                    cmd.Parameters.Add(
                        "@Username", SqlDbType.NVarChar, 50)
                        .Value = username;

                    cmd.Parameters.Add(
                        "@Phone", SqlDbType.NVarChar, 20)
                        .Value = phone.Length == 0
                        ? (object)DBNull.Value
                        : phone;

                    cmd.Parameters.Add(
                        "@Address", SqlDbType.NVarChar, 255)
                        .Value = address.Length == 0
                        ? (object)DBNull.Value
                        : address;

                    con.Open();

                    int updated = cmd.ExecuteNonQuery();

                    if (updated == 0)
                    {
                        ShowMessage(
                            "Update failed. Username may already " +
                            "exist or customer was not found.",
                            true);
                        return;
                    }
                }

                gvUsers.EditIndex = -1;
                LoadUsers();

                ShowMessage(
                    "Customer updated successfully.",
                    false);
            }
            catch (SqlException)
            {
                ShowMessage(
                    "Unable to update customer. " +
                    "The username may already be in use.",
                    true);
            }
        }

        protected void gvUsers_RowDeleting(
            object sender,
            GridViewDeleteEventArgs e)
        {
            if (!User.Identity.IsAuthenticated ||
                !User.IsInRole("Admin"))
            {
                return;
            }

            int userId = Convert.ToInt32(
                gvUsers.DataKeys[e.RowIndex].Value);

            try
            {
                // Preserve all existing business records.
                // Never delete accounts with orders,
                // cart items or reviews.

                const string query = @"
                    DELETE FROM Users
                    WHERE UserID = @UserID
                      AND Role = 'Customer'
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM Orders
                          WHERE UserID = @UserID
                      )
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM CartItems
                          WHERE UserID = @UserID
                      )
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM Reviews
                          WHERE UserID = @UserID
                      )";

                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@UserID", SqlDbType.Int)
                        .Value = userId;

                    con.Open();

                    int deleted = cmd.ExecuteNonQuery();

                    gvUsers.EditIndex = -1;
                    LoadUsers();

                    if (deleted == 1)
                    {
                        ShowMessage(
                            "Customer deleted successfully.",
                            false);
                    }
                    else
                    {
                        ShowMessage(
                            "This customer cannot be deleted " +
                            "because the account has existing " +
                            "orders, cart items or reviews.",
                            true);
                    }
                }
            }
            catch (SqlException)
            {
                ShowMessage(
                    "Unable to delete customer. " +
                    "Related records must be preserved.",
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
