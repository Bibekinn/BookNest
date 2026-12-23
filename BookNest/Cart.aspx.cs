
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookNest
{
    public partial class Cart : Page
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
                    Server.UrlEncode(Request.RawUrl), false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!User.IsInRole("Customer"))
            {
                Response.TrySkipIisCustomErrors = true;
                Response.StatusCode = 403;
                lblMessage.Text =
                    "Only customer accounts can use the shopping cart.";

                gvCart.Visible = false;
                return;
            }

            if (!IsPostBack)
            {
                LoadCart();
            }
        }

        private void LoadCart()
        {
            DataTable cart = new DataTable();

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        c.CartItemID,
                        b.Title,
                        b.Price,
                        b.StockQuantity,
                        c.Quantity,
                        (b.Price * c.Quantity) AS Subtotal
                    FROM CartItems c
                    INNER JOIN Books b
                        ON c.BookID = b.BookID
                    INNER JOIN Users u
                        ON c.UserID = u.UserID
                    WHERE u.Email = @Email
                      AND u.Role = 'Customer'
                    ORDER BY c.CartItemID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@Email", SqlDbType.NVarChar, 150)
                        .Value = User.Identity.Name;

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(cart);
                    }
                }
            }

            gvCart.DataSource = cart;
            gvCart.DataBind();

            decimal total = 0;

            foreach (DataRow row in cart.Rows)
            {
                total += Convert.ToDecimal(row["Subtotal"]);
            }

            lblTotal.Text = total.ToString("C2");

            if (cart.Rows.Count == 0)
            {
                lblMessage.Text = "Your cart is currently empty.";
            }
        }

        protected void gvCart_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (!User.Identity.IsAuthenticated ||
                !User.IsInRole("Customer"))
            {
                return;
            }

            if (e.CommandName != "UpdateQuantity" &&
                e.CommandName != "RemoveItem")
            {
                return;
            }

            int rowIndex;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument), out rowIndex))
            {
                lblMessage.Text = "Invalid cart item.";
                return;
            }

            if (rowIndex < 0 || rowIndex >= gvCart.Rows.Count)
            {
                lblMessage.Text = "Invalid cart item.";
                return;
            }

            int cartItemId =
                Convert.ToInt32(gvCart.DataKeys[rowIndex].Value);

            if (e.CommandName == "RemoveItem")
            {
                RemoveCartItem(cartItemId);
                return;
            }

            GridViewRow row = gvCart.Rows[rowIndex];

            TextBox txtQuantity =
                row.FindControl("txtQuantity") as TextBox;

            int quantity;

            if (txtQuantity == null ||
                !int.TryParse(txtQuantity.Text, out quantity) ||
                quantity < 1)
            {
                lblMessage.Text =
                    "Please enter a valid quantity of at least 1.";
                return;
            }

            UpdateCartQuantity(cartItemId, quantity);
        }

        private void UpdateCartQuantity(
            int cartItemId, int quantity)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string query = @"
                            DECLARE @Stock INT;

                            SELECT @Stock = b.StockQuantity
                            FROM CartItems c
                            INNER JOIN Books b WITH (UPDLOCK, HOLDLOCK)
                                ON c.BookID = b.BookID
                            INNER JOIN Users u
                                ON c.UserID = u.UserID
                            WHERE c.CartItemID = @CartItemID
                              AND u.Email = @Email
                              AND u.Role = 'Customer'
                              AND b.IsActive = 1;

                            IF @Stock IS NULL
                                THROW 50001, 'Cart item not found.', 1;

                            IF @Quantity > @Stock
                                THROW 50002, 'Insufficient stock.', 1;

                            UPDATE c
                            SET Quantity = @Quantity
                            FROM CartItems c
                            INNER JOIN Users u
                                ON c.UserID = u.UserID
                            WHERE c.CartItemID = @CartItemID
                              AND u.Email = @Email
                              AND u.Role = 'Customer';";

                        using (SqlCommand cmd =
                            new SqlCommand(query, con, transaction))
                        {
                            cmd.Parameters.Add(
                                "@CartItemID", SqlDbType.Int)
                                .Value = cartItemId;

                            cmd.Parameters.Add(
                                "@Quantity", SqlDbType.Int)
                                .Value = quantity;

                            cmd.Parameters.Add(
                                "@Email", SqlDbType.NVarChar, 150)
                                .Value = User.Identity.Name;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        LoadCart();
                        lblMessage.Text =
                            "Cart quantity updated successfully.";
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();

                        if (ex.Number == 50002)
                        {
                            lblMessage.Text =
                                "Requested quantity exceeds available stock.";
                        }
                        else
                        {
                            lblMessage.Text =
                                "Unable to update the cart item.";
                        }
                    }
                }
            }
        }

        private void RemoveCartItem(int cartItemId)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    DELETE c
                    FROM CartItems c
                    INNER JOIN Users u
                        ON c.UserID = u.UserID
                    WHERE c.CartItemID = @CartItemID
                      AND u.Email = @Email
                      AND u.Role = 'Customer'";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@CartItemID", SqlDbType.Int)
                        .Value = cartItemId;

                    cmd.Parameters.Add(
                        "@Email", SqlDbType.NVarChar, 150)
                        .Value = User.Identity.Name;

                    con.Open();
                    int affectedRows = cmd.ExecuteNonQuery();

                    LoadCart();

                    lblMessage.Text = affectedRows > 0
                        ? "Book removed from your cart."
                        : "Cart item not found.";
                }
            }
        }
    }
}
