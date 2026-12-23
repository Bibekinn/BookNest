
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace BookNest
{
    public partial class OrderConfirmation : Page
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

            if (!User.IsInRole("Customer"))
            {
                Response.StatusCode = 403;

                ShowNotFound(
                    "You do not have permission to view this page.");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrder();
            }
        }

        private void LoadOrder()
        {
            int orderId;

            if (!int.TryParse(
                Request.QueryString["orderId"], out orderId)
                || orderId <= 0)
            {
                ShowNotFound("Invalid order number.");
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    con.Open();

                    string orderQuery = @"
                        SELECT
                            o.OrderID,
                            o.OrderDate,
                            o.TotalAmount,
                            o.DeliveryAddress,
                            o.OrderStatus,
                            p.PaymentMethod,
                            p.PaymentStatus
                        FROM Orders o
                        INNER JOIN Users u
                            ON o.UserID = u.UserID
                        INNER JOIN Payments p
                            ON o.OrderID = p.OrderID
                        WHERE o.OrderID = @OrderID
                          AND u.Email = @Email
                          AND u.Role = 'Customer'";

                    using (SqlCommand cmd =
                        new SqlCommand(orderQuery, con))
                    {
                        cmd.Parameters.Add(
                            "@OrderID", SqlDbType.Int)
                            .Value = orderId;

                        cmd.Parameters.Add(
                            "@Email", SqlDbType.NVarChar, 150)
                            .Value = User.Identity.Name;

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowNotFound(
                                    "This order does not exist or " +
                                    "you do not have permission to view it.");
                                return;
                            }

                            lblOrderID.Text =
                                reader["OrderID"].ToString();

                            lblOrderDate.Text =
                                Convert.ToDateTime(
                                    reader["OrderDate"])
                                .ToString("MMMM dd, yyyy hh:mm tt");

                            lblTotal.Text =
                                Convert.ToDecimal(
                                    reader["TotalAmount"])
                                .ToString("C2");

                            lblDeliveryAddress.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["DeliveryAddress"]));

                            lblOrderStatus.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["OrderStatus"]));

                            lblPaymentMethod.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["PaymentMethod"]));

                            lblPaymentStatus.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["PaymentStatus"]));
                        }
                    }

                    string itemsQuery = @"
                        SELECT
                            b.Title,
                            oi.Quantity,
                            oi.UnitPrice,
                            (oi.Quantity * oi.UnitPrice)
                                AS Subtotal
                        FROM OrderItems oi
                        INNER JOIN Books b
                            ON oi.BookID = b.BookID
                        WHERE oi.OrderID = @OrderID
                        ORDER BY oi.OrderItemID";

                    using (SqlCommand cmd =
                        new SqlCommand(itemsQuery, con))
                    {
                        cmd.Parameters.Add(
                            "@OrderID", SqlDbType.Int)
                            .Value = orderId;

                        DataTable orderItems = new DataTable();

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(orderItems);
                        }

                        gvOrderItems.DataSource = orderItems;
                        gvOrderItems.DataBind();
                    }

                    pnlOrder.Visible = true;
                    pnlNotFound.Visible = false;
                }
            }
            catch (Exception)
            {
                ShowNotFound(
                    "We could not load your order right now. " +
                    "Please try again later.");
            }
        }

        private void ShowNotFound(string message)
        {
            pnlOrder.Visible = false;
            pnlNotFound.Visible = true;
            lblError.Text = Server.HtmlEncode(message);
        }
    }
}
