
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookNest.Admin
{
    public partial class Payments : Page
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

                pnlPayments.Visible = false;

                ShowMessage(
                    "Access denied. Admin accounts only.",
                    true);

                return;
            }

            if (!IsPostBack)
            {
                LoadPayments();
            }
        }

        private void LoadPayments()
        {
            try
            {
                DataTable payments = new DataTable();

                const string query = @"
                    SELECT
                        o.OrderID,
                        u.FullName AS CustomerName,
                        o.OrderDate,
                        o.TotalAmount,
                        o.OrderStatus,
                        p.PaymentMethod,
                        p.PaymentStatus
                    FROM Payments p
                    INNER JOIN Orders o
                        ON p.OrderID = o.OrderID
                    INNER JOIN Users u
                        ON o.UserID = u.UserID
                    WHERE p.PaymentMethod = 'COD'
                    ORDER BY o.OrderDate DESC,
                             o.OrderID DESC";

                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd))
                {
                    adapter.Fill(payments);
                }

                gvPayments.DataSource = payments;
                gvPayments.DataBind();

                pnlPayments.Visible = true;

                if (payments.Rows.Count == 0)
                {
                    ShowMessage(
                        "No COD payments found.",
                        false);
                }
            }
            catch (Exception)
            {
                pnlPayments.Visible = false;

                ShowMessage(
                    "Unable to load COD payments.",
                    true);
            }
        }

        protected void gvPayments_RowDataBound(
            object sender,
            GridViewRowEventArgs e)
        {
            if (e.Row.RowType !=
                DataControlRowType.DataRow)
            {
                return;
            }

            DataRowView data =
                e.Row.DataItem as DataRowView;

            if (data == null)
            {
                return;
            }

            string orderStatus =
                Convert.ToString(data["OrderStatus"]);

            string paymentStatus =
                Convert.ToString(data["PaymentStatus"]);

            Button btnMarkPaid =
                e.Row.FindControl("btnMarkPaid") as Button;

            if (btnMarkPaid == null)
            {
                return;
            }

            bool canMarkPaid =
                orderStatus == "Delivered" &&
                paymentStatus == "Unpaid";

            btnMarkPaid.Enabled = canMarkPaid;

            if (!canMarkPaid)
            {
                btnMarkPaid.Text =
                    paymentStatus == "Paid"
                    ? "Already Paid"
                    : "Not Available";

                btnMarkPaid.CssClass =
                    "btn btn-sm btn-secondary";
            }
        }

        protected void gvPayments_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (!User.Identity.IsAuthenticated ||
                !User.IsInRole("Admin"))
            {
                return;
            }

            if (e.CommandName != "MarkPaid")
            {
                return;
            }

            int rowIndex;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out rowIndex))
            {
                ShowMessage("Invalid payment.", true);
                return;
            }

            if (rowIndex < 0 ||
                rowIndex >= gvPayments.Rows.Count)
            {
                ShowMessage("Invalid payment.", true);
                return;
            }

            int orderId = Convert.ToInt32(
                gvPayments.DataKeys[rowIndex].Value);

            MarkPaymentAsPaid(orderId);
        }

        private void MarkPaymentAsPaid(int orderId)
        {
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
                            const string orderQuery = @"
                                SELECT OrderStatus
                                FROM Orders WITH (UPDLOCK, HOLDLOCK)
                                WHERE OrderID = @OrderID";

                            string orderStatus = null;

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    orderQuery,
                                    con,
                                    transaction))
                            {
                                cmd.Parameters.Add(
                                    "@OrderID", SqlDbType.Int)
                                    .Value = orderId;

                                object result =
                                    cmd.ExecuteScalar();

                                if (result != null &&
                                    result != DBNull.Value)
                                {
                                    orderStatus =
                                        Convert.ToString(result);
                                }
                            }

                            if (orderStatus != "Delivered")
                            {
                                throw new InvalidOperationException(
                                    "Only delivered orders can " +
                                    "be marked as paid.");
                            }

                            const string paymentQuery = @"
                                SELECT PaymentStatus
                                FROM Payments WITH (UPDLOCK, HOLDLOCK)
                                WHERE OrderID = @OrderID
                                  AND PaymentMethod = 'COD'";

                            string paymentStatus = null;

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    paymentQuery,
                                    con,
                                    transaction))
                            {
                                cmd.Parameters.Add(
                                    "@OrderID", SqlDbType.Int)
                                    .Value = orderId;

                                object result =
                                    cmd.ExecuteScalar();

                                if (result != null &&
                                    result != DBNull.Value)
                                {
                                    paymentStatus =
                                        Convert.ToString(result);
                                }
                            }

                            if (paymentStatus != "Unpaid")
                            {
                                throw new InvalidOperationException(
                                    "Payment is already processed " +
                                    "or is not available.");
                            }

                            const string updateQuery = @"
                                UPDATE Payments
                                SET PaymentStatus = 'Paid',
                                    PaymentDate = GETDATE()
                                WHERE OrderID = @OrderID
                                  AND PaymentMethod = 'COD'
                                  AND PaymentStatus = 'Unpaid'";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    updateQuery,
                                    con,
                                    transaction))
                            {
                                cmd.Parameters.Add(
                                    "@OrderID", SqlDbType.Int)
                                    .Value = orderId;

                                int updated =
                                    cmd.ExecuteNonQuery();

                                if (updated != 1)
                                {
                                    throw new InvalidOperationException(
                                        "Payment could not be updated.");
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

                LoadPayments();

                ShowMessage(
                    "Payment for Order #" + orderId +
                    " marked as Paid successfully.",
                    false);
            }
            catch (InvalidOperationException ex)
            {
                LoadPayments();

                ShowMessage(ex.Message, true);
            }
            catch (Exception)
            {
                LoadPayments();

                ShowMessage(
                    "Unable to update payment status. " +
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
