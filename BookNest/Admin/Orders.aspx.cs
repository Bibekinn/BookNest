
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookNest.Admin
{
    public partial class Orders : Page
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
                    Server.UrlEncode(Request.RawUrl),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!User.IsInRole("Admin"))
            {
                Response.StatusCode = 403;
                Response.TrySkipIisCustomErrors = true;

                lblMessage.Text =
                    "Access denied. Admin accounts only.";

                pnlOrders.Visible = false;
                return;
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            try
            {
                DataTable orders = new DataTable();

                const string query = @"
                    SELECT
                        o.OrderID,
                        u.FullName AS CustomerName,
                        u.Email,
                        o.OrderDate,
                        o.TotalAmount,
                        o.OrderStatus,
                        ISNULL(p.PaymentStatus, 'Unpaid')
                            AS PaymentStatus
                    FROM Orders o
                    INNER JOIN Users u
                        ON o.UserID = u.UserID
                    LEFT JOIN Payments p
                        ON o.OrderID = p.OrderID
                    ORDER BY o.OrderDate DESC,
                             o.OrderID DESC";

                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(orders);
                    }
                }

                gvOrders.DataSource = orders;
                gvOrders.DataBind();

                pnlOrders.Visible = true;

                if (orders.Rows.Count == 0)
                {
                    lblMessage.Text =
                        "No orders have been placed yet.";
                }
            }
            catch (Exception)
            {
                lblMessage.Text =
                    "Unable to load orders right now.";

                pnlOrders.Visible = false;
            }
        }

        protected void gvOrders_RowDataBound(
            object sender,
            GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
            {
                return;
            }

            DataRowView data =
                e.Row.DataItem as DataRowView;

            if (data == null)
            {
                return;
            }

            string currentStatus =
                Convert.ToString(data["OrderStatus"]);

            DropDownList ddlStatus =
                e.Row.FindControl("ddlStatus") as DropDownList;

            Button btnUpdate =
                e.Row.FindControl("btnUpdate") as Button;

            if (ddlStatus == null)
            {
                return;
            }

            ListItem selected =
                ddlStatus.Items.FindByValue(currentStatus);

            if (selected != null)
            {
                ddlStatus.ClearSelection();
                selected.Selected = true;
            }

            bool isFinal =
                currentStatus == "Cancelled" ||
                currentStatus == "Delivered";

            if (isFinal)
            {
                ddlStatus.Enabled = false;

                if (btnUpdate != null)
                {
                    btnUpdate.Enabled = false;
                }
            }
        }

        protected void gvOrders_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (!User.Identity.IsAuthenticated ||
                !User.IsInRole("Admin"))
            {
                return;
            }

            if (e.CommandName != "SaveStatus")
            {
                return;
            }

            int rowIndex;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out rowIndex))
            {
                ShowMessage("Invalid order.", true);
                return;
            }

            if (rowIndex < 0 ||
                rowIndex >= gvOrders.Rows.Count)
            {
                ShowMessage("Invalid order.", true);
                return;
            }

            int orderId = Convert.ToInt32(
                gvOrders.DataKeys[rowIndex].Value);

            GridViewRow row =
                gvOrders.Rows[rowIndex];

            DropDownList ddlStatus =
                row.FindControl("ddlStatus") as DropDownList;

            if (ddlStatus == null)
            {
                ShowMessage("Status not found.", true);
                return;
            }

            string newStatus =
                ddlStatus.SelectedValue;

            UpdateOrderStatus(orderId, newStatus);
        }

        private void UpdateOrderStatus(
            int orderId,
            string newStatus)
        {
            if (newStatus != "Pending" &&
                newStatus != "Out for Delivery" &&
                newStatus != "Delivered" &&
                newStatus != "Cancelled")
            {
                ShowMessage("Invalid status.", true);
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
                            string currentStatus = null;

                            const string selectQuery = @"
                                SELECT OrderStatus
                                FROM Orders WITH (UPDLOCK, HOLDLOCK)
                                WHERE OrderID = @OrderID";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    selectQuery,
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
                                    currentStatus =
                                        Convert.ToString(result);
                                }
                            }

                            if (currentStatus == null)
                            {
                                throw new InvalidOperationException(
                                    "Order not found.");
                            }

                            if (currentStatus == "Cancelled")
                            {
                                throw new InvalidOperationException(
                                    "Cancelled orders cannot be reopened.");
                            }

                            if (currentStatus == "Delivered" &&
                                newStatus != "Delivered")
                            {
                                throw new InvalidOperationException(
                                    "Delivered orders cannot be changed here.");
                            }

                            bool allowed =
                                currentStatus == newStatus ||

                                (currentStatus == "Pending" &&
                                    (newStatus == "Out for Delivery" ||
                                     newStatus == "Cancelled")) ||

                                (currentStatus == "Out for Delivery" &&
                                    (newStatus == "Delivered" ||
                                     newStatus == "Cancelled"));

                            if (!allowed)
                            {
                                throw new InvalidOperationException(
                                    "Invalid status change. " +
                                    "Follow the delivery stages in order.");
                            }

                            if (newStatus == "Cancelled" &&
                                currentStatus != "Cancelled")
                            {
                                const string restoreStockQuery = @"
                                    UPDATE b
                                    SET b.StockQuantity =
                                        b.StockQuantity + x.TotalQuantity
                                    FROM Books b
                                    INNER JOIN
                                    (
                                        SELECT
                                            BookID,
                                            SUM(Quantity) AS TotalQuantity
                                        FROM OrderItems
                                        WHERE OrderID = @OrderID
                                        GROUP BY BookID
                                    ) x ON b.BookID = x.BookID";

                                using (SqlCommand restore =
                                    new SqlCommand(
                                        restoreStockQuery,
                                        con,
                                        transaction))
                                {
                                    restore.Parameters.Add(
                                        "@OrderID",
                                        SqlDbType.Int
                                    ).Value = orderId;

                                    restore.ExecuteNonQuery();
                                }
                            }

                            const string updateQuery = @"
                                UPDATE Orders
                                SET OrderStatus = @Status
                                WHERE OrderID = @OrderID";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    updateQuery,
                                    con,
                                    transaction))
                            {
                                cmd.Parameters.Add(
                                    "@OrderID", SqlDbType.Int)
                                    .Value = orderId;

                                cmd.Parameters.Add(
                                    "@Status",
                                    SqlDbType.NVarChar,
                                    20
                                ).Value = newStatus;

                                cmd.ExecuteNonQuery();
                            }

                            if (newStatus == "Cancelled")
                            {
                                const string paymentQuery = @"
                                    UPDATE Payments
                                    SET PaymentStatus = 'Cancelled'
                                    WHERE OrderID = @OrderID
                                      AND PaymentStatus = 'Unpaid'";

                                using (SqlCommand cmd =
                                    new SqlCommand(
                                        paymentQuery,
                                        con,
                                        transaction))
                                {
                                    cmd.Parameters.Add(
                                        "@OrderID",
                                        SqlDbType.Int
                                    ).Value = orderId;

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

                LoadOrders();

                ShowMessage(
                    "Order #" + orderId +
                    " updated to " + newStatus + ".",
                    false);
            }
            catch (InvalidOperationException ex)
            {
                LoadOrders();
                ShowMessage(ex.Message, true);
            }
            catch (Exception)
            {
                LoadOrders();

                ShowMessage(
                    "Unable to update order status. " +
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
