
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace BookNest
{
    public partial class OrderTracking : Page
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
                ShowError("Access denied.");
                return;
            }

            if (!IsPostBack)
            {
                LoadTracking();
            }
        }

        private void LoadTracking()
        {
            int orderId;

            if (!int.TryParse(
                Request.QueryString["orderId"],
                out orderId) || orderId <= 0)
            {
                ShowError("Invalid order number.");
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    string query = @"
                        SELECT
                            o.OrderID,
                            o.OrderDate,
                            o.TotalAmount,
                            o.OrderStatus,
                            o.DeliveryAddress,
                            o.RecipientName,
                            o.RecipientPhone,
                            p.PaymentStatus
                        FROM Orders o
                        INNER JOIN Users u
                            ON o.UserID = u.UserID
                        LEFT JOIN Payments p
                            ON o.OrderID = p.OrderID
                        WHERE o.OrderID = @OrderID
                          AND u.Email = @Email
                          AND u.Role = 'Customer'";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@OrderID", SqlDbType.Int)
                            .Value = orderId;

                        cmd.Parameters.Add(
                            "@Email", SqlDbType.NVarChar, 150)
                            .Value = User.Identity.Name;

                        con.Open();

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowError(
                                    "Order not found or you do not " +
                                    "have permission to view it.");
                                return;
                            }

                            lblOrderID.Text =
                                reader["OrderID"].ToString();

                            lblOrderDate.Text =
                                Convert.ToDateTime(
                                    reader["OrderDate"])
                                .ToString("MMM dd, yyyy hh:mm tt");

                            lblTotal.Text =
                                Convert.ToDecimal(
                                    reader["TotalAmount"])
                                .ToString("C2");

                            string status =
                                Convert.ToString(
                                    reader["OrderStatus"]);

                            lblOrderStatus.Text =
                                Server.HtmlEncode(status);

                            lblPaymentStatus.Text =
                                reader["PaymentStatus"] == DBNull.Value
                                ? "Unavailable"
                                : Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["PaymentStatus"]));

                            lblRecipient.Text =
                                DisplayValue(reader["RecipientName"]);

                            lblPhone.Text =
                                DisplayValue(reader["RecipientPhone"]);

                            lblAddress.Text =
                                DisplayValue(reader["DeliveryAddress"]);

                            lnkOrderDetails.NavigateUrl =
                                ResolveUrl(
                                    "~/OrderConfirmation.aspx?orderId=" +
                                    orderId);

                            ShowProgress(status);

                            pnlTracking.Visible = true;
                            pnlError.Visible = false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                ShowError(
                    "Unable to load delivery tracking right now.");
            }
        }

        private string DisplayValue(object value)
        {
            if (value == null ||
                value == DBNull.Value ||
                string.IsNullOrWhiteSpace(
                    Convert.ToString(value)))
            {
                return "Not available";
            }

            return Server.HtmlEncode(
                Convert.ToString(value));
        }

        private void ShowProgress(string status)
        {
            pnlCancelled.Visible =
                string.Equals(
                    status,
                    "Cancelled",
                    StringComparison.OrdinalIgnoreCase);

            pnlProgress.Visible = !pnlCancelled.Visible;

            if (pnlCancelled.Visible)
            {
                return;
            }

            int stage = 0;

            if (string.Equals(
                status, "Pending",
                StringComparison.OrdinalIgnoreCase))
            {
                stage = 1;
            }
            else if (string.Equals(
                status, "Out for Delivery",
                StringComparison.OrdinalIgnoreCase))
            {
                stage = 2;
            }
            else if (string.Equals(
                status, "Delivered",
                StringComparison.OrdinalIgnoreCase))
            {
                stage = 3;
            }

            lblPending.Text = stage >= 1
                ? "✓ Pending — Completed"
                : "○ Pending";

            lblOutForDelivery.Text = stage >= 2
                ? "✓ Out for Delivery — Completed"
                : "○ Out for Delivery";

            lblDelivered.Text = stage >= 3
                ? "✓ Delivered — Completed"
                : "○ Delivered";

            if (stage == 0)
            {
                pnlProgress.Visible = false;
            }
        }

        private void ShowError(string message)
        {
            pnlTracking.Visible = false;
            pnlError.Visible = true;

            lblError.Text =
                Server.HtmlEncode(message);
        }
    }
}
