
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace BookNest
{
    public partial class MyOrders : Page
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

                lblMessage.Text =
                    "Only customer accounts can view order history.";

                gvOrders.Visible = false;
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

                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                {
                    string query = @"
                        SELECT
                            o.OrderID,
                            o.OrderDate,
                            o.TotalAmount,
                            o.OrderStatus,
                            ISNULL(p.PaymentMethod, 'COD')
                                AS PaymentMethod,
                            ISNULL(p.PaymentStatus, 'Unpaid')
                                AS PaymentStatus
                        FROM Orders o
                        INNER JOIN Users u
                            ON o.UserID = u.UserID
                        LEFT JOIN Payments p
                            ON o.OrderID = p.OrderID
                        WHERE u.Email = @Email
                          AND u.Role = 'Customer'
                        ORDER BY o.OrderDate DESC,
                                 o.OrderID DESC";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@Email",
                            SqlDbType.NVarChar,
                            150
                        ).Value = User.Identity.Name;

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(orders);
                        }
                    }
                }

                gvOrders.DataSource = orders;
                gvOrders.DataBind();

                if (orders.Rows.Count == 0)
                {
                    lblMessage.Text =
                        "You have not placed any orders yet.";
                }
                else
                {
                    lblMessage.Text =
                        "Total Orders: " + orders.Rows.Count;
                }
            }
            catch (Exception)
            {
                gvOrders.Visible = false;

                lblMessage.Text =
                    "Unable to load your orders right now. " +
                    "Please try again later.";
            }
        }
    }
}
