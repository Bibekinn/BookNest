
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BookNest.Data;

namespace BookNest
{
    public partial class Checkout : Page
    {
        private const string CheckoutTokenSessionKey = "CheckoutToken";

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
                RedirectToLogin();
                return;
            }

            if (!User.IsInRole("Customer"))
            {
                DenyCheckout();
                return;
            }

            try
            {
                UserAccount customer =
                    new UserRepository().FindByEmail(
                        User.Identity.Name);

                if (customer == null ||
                    customer.Role != "Customer")
                {
                    DenyCheckout();
                    return;
                }

                if (!IsPostBack)
                {
                    PrefillDeliveryInfo(customer);
                    IssueCheckoutToken();
                }

                LoadOrderSummary();
            }
            catch (Exception)
            {
                ShowError(
                    "We could not load your checkout details right now. " +
                    "Please try again.");

                CheckoutPanel.Visible = false;
                EmptyCartPanel.Visible = false;
            }
        }

        // COUNTRY-SPECIFIC PHONE VALIDATION
        protected void cvPhone_ServerValidate(
            object source,
            ServerValidateEventArgs args)
        {
            string normalizedPhone;

            args.IsValid = TryNormalizePhone(
                ddlCountryCode.SelectedValue,
                args.Value,
                out normalizedPhone);
        }

        private static bool TryNormalizePhone(
            string countryCode,
            string input,
            out string normalizedPhone)
        {
            normalizedPhone = string.Empty;

            string phone = Regex.Replace(
                input ?? string.Empty,
                @"[\s()\-]",
                "");

            string pattern;

            switch (countryCode)
            {
                case "+977":
                    // Nepal: 10 digits starting 96, 97 or 98
                    pattern = @"^9[678]\d{8}$";
                    break;

                case "+1":
                    // USA / Canada: 10-digit NANP format
                    pattern = @"^[2-9]\d{2}[2-9]\d{6}$";
                    break;

                case "+91":
                    // India: 10-digit mobile number
                    pattern = @"^[6-9]\d{9}$";
                    break;

                case "+44":
                    // UK mobile: 7XXXXXXXXX or 07XXXXXXXXX
                    pattern = @"^(?:7\d{9}|07\d{9})$";
                    break;

                case "+61":
                    // Australia mobile: 4XXXXXXXX or 04XXXXXXXX
                    pattern = @"^(?:4\d{8}|04\d{8})$";
                    break;

                case "+971":
                    // UAE mobile: 5XXXXXXXX or 05XXXXXXXX
                    pattern = @"^(?:5\d{8}|05\d{8})$";
                    break;

                default:
                    return false;
            }

            if (!Regex.IsMatch(phone, pattern))
            {
                return false;
            }

            // Remove national trunk prefix before storing
            // the number in international format.
            if ((countryCode == "+44" ||
                 countryCode == "+61" ||
                 countryCode == "+971") &&
                phone.StartsWith("0"))
            {
                phone = phone.Substring(1);
            }

            normalizedPhone = phone;

            string completeNumber =
                countryCode + normalizedPhone;

            return Regex.IsMatch(
                completeNumber,
                @"^\+[1-9][0-9]{6,14}$");
        }

        protected void btnPlaceOrder_Click(
            object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated ||
                !User.IsInRole("Customer"))
            {
                DenyCheckout();
                return;
            }

            if (!Page.IsValid)
            {
                return;
            }

            string fullName =
                (txtFullName.Text ?? string.Empty).Trim();

            string phone =
                (txtPhone.Text ?? string.Empty).Trim();

            string address =
                (txtAddress.Text ?? string.Empty).Trim();

            string countryCode =
                ddlCountryCode.SelectedValue;

            string normalizedPhone;

            // Always validate on the server.
            if (!TryNormalizePhone(
                countryCode,
                phone,
                out normalizedPhone))
            {
                ShowError(
                    "Invalid mobile number for the selected country.");
                return;
            }

            string internationalPhone =
                countryCode + normalizedPhone;

            if (string.IsNullOrWhiteSpace(fullName) ||
                fullName.Length > 100 ||
                string.IsNullOrWhiteSpace(address) ||
                address.Length > 255)
            {
                ShowError(
                    "Please enter valid delivery details.");
                return;
            }

            decimal? latitude = ParseCoordinate(
                hfLatitude.Value, -90m, 90m);

            decimal? longitude = ParseCoordinate(
                hfLongitude.Value, -180m, 180m);

            if (latitude.HasValue != longitude.HasValue)
            {
                latitude = null;
                longitude = null;
            }

            string submittedToken =
                (hfCheckoutToken.Value ?? string.Empty).Trim();

            string sessionToken =
                Session[CheckoutTokenSessionKey] as string;

            if (string.IsNullOrEmpty(submittedToken) ||
                string.IsNullOrEmpty(sessionToken) ||
                !string.Equals(
                    submittedToken,
                    sessionToken,
                    StringComparison.Ordinal))
            {
                ShowError(
                    "This order has already been submitted. " +
                    "Please review your cart before trying again.");

                AllowRetry();
                return;
            }

            Session.Remove(CheckoutTokenSessionKey);

            try
            {
                int orderId = PlaceOrder(
                    address,
                    fullName,
                    internationalPhone,
                    latitude,
                    longitude);

                Response.Redirect(
                    "~/OrderConfirmation.aspx?orderId=" +
                    orderId,
                    false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (CheckoutException ex)
            {
                ShowError(ex.Message);
                AllowRetry();
            }
            catch (Exception)
            {
                ShowError(
                    "We could not place your order right now. " +
                    "Please try again.");

                AllowRetry();
            }
        }

        private int PlaceOrder(
            string deliveryAddress,
            string recipientName,
            string recipientPhone,
            decimal? latitude,
            decimal? longitude)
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
                        int userId =
                            GetCustomerId(con, transaction);

                        if (userId <= 0)
                        {
                            throw new CheckoutException(
                                "Only customer accounts can use checkout.");
                        }

                        List<CartLine> cartLines =
                            GetCartLines(
                                con, transaction, userId);

                        if (cartLines.Count == 0)
                        {
                            throw new CheckoutException(
                                "Your cart is empty. " +
                                "Add books before placing an order.");
                        }

                        decimal totalAmount = 0m;

                        foreach (CartLine line in cartLines)
                        {
                            if (line.Quantity < 1)
                            {
                                throw new CheckoutException(
                                    "Invalid cart quantity.");
                            }

                            if (line.StockQuantity < line.Quantity)
                            {
                                throw new CheckoutException(
                                    "Not enough stock for '" +
                                    line.Title + "'. Only " +
                                    line.StockQuantity + " left.");
                            }

                            totalAmount +=
                                line.UnitPrice * line.Quantity;
                        }

                        int orderId = InsertOrder(
                            con,
                            transaction,
                            userId,
                            totalAmount,
                            deliveryAddress,
                            recipientName,
                            recipientPhone,
                            latitude,
                            longitude);

                        foreach (CartLine line in cartLines)
                        {
                            InsertOrderItem(
                                con,
                                transaction,
                                orderId,
                                line);

                            DeductStock(
                                con,
                                transaction,
                                line);
                        }

                        InsertPayment(
                            con, transaction, orderId);

                        ClearCart(
                            con, transaction, userId);

                        transaction.Commit();

                        return orderId;
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception)
                        {
                        }

                        throw;
                    }
                }
            }
        }

        private int GetCustomerId(
            SqlConnection con,
            SqlTransaction transaction)
        {
            const string query = @"
                SELECT UserID
                FROM Users WITH (UPDLOCK, HOLDLOCK)
                WHERE Email = @Email
                  AND Role = 'Customer'";

            using (SqlCommand cmd =
                new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.Add(
                    "@Email", SqlDbType.NVarChar, 150)
                    .Value = User.Identity.Name;

                object result = cmd.ExecuteScalar();

                return result == null ||
                       result == DBNull.Value
                    ? 0
                    : Convert.ToInt32(result);
            }
        }

        private List<CartLine> GetCartLines(
            SqlConnection con,
            SqlTransaction transaction,
            int userId)
        {
            const string query = @"
                SELECT
                    c.BookID,
                    b.Title,
                    b.Price,
                    c.Quantity,
                    b.StockQuantity
                FROM CartItems c WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN Books b WITH (UPDLOCK, HOLDLOCK)
                    ON c.BookID = b.BookID
                WHERE c.UserID = @UserID
                ORDER BY c.CartItemID";

            List<CartLine> lines =
                new List<CartLine>();

            using (SqlCommand cmd =
                new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.Add(
                    "@UserID", SqlDbType.Int)
                    .Value = userId;

                using (SqlDataReader reader =
                    cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lines.Add(new CartLine
                        {
                            BookID = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            UnitPrice = reader.GetDecimal(2),
                            Quantity = reader.GetInt32(3),
                            StockQuantity = reader.GetInt32(4)
                        });
                    }
                }
            }

            return lines;
        }

        private int InsertOrder(
            SqlConnection con,
            SqlTransaction transaction,
            int userId,
            decimal totalAmount,
            string deliveryAddress,
            string recipientName,
            string recipientPhone,
            decimal? latitude,
            decimal? longitude)
        {
            const string query = @"
                INSERT INTO Orders
                    (
                        UserID,
                        TotalAmount,
                        DeliveryAddress,
                        OrderStatus,
                        RecipientName,
                        RecipientPhone,
                        DeliveryLatitude,
                        DeliveryLongitude
                    )
                VALUES
                    (
                        @UserID,
                        @TotalAmount,
                        @DeliveryAddress,
                        'Pending',
                        @RecipientName,
                        @RecipientPhone,
                        @DeliveryLatitude,
                        @DeliveryLongitude
                    );

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand cmd =
                new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.Add(
                    "@UserID", SqlDbType.Int)
                    .Value = userId;

                SqlParameter totalParameter =
                    cmd.Parameters.Add(
                        "@TotalAmount", SqlDbType.Decimal);

                totalParameter.Value = totalAmount;
                totalParameter.Precision = 10;
                totalParameter.Scale = 2;

                cmd.Parameters.Add(
                    "@DeliveryAddress", SqlDbType.NVarChar, 255)
                    .Value = deliveryAddress;

                cmd.Parameters.Add(
                    "@RecipientName", SqlDbType.NVarChar, 100)
                    .Value = recipientName;

                cmd.Parameters.Add(
                    "@RecipientPhone", SqlDbType.NVarChar, 25)
                    .Value = recipientPhone;

                SqlParameter latParam =
                    cmd.Parameters.Add(
                        "@DeliveryLatitude", SqlDbType.Decimal);

                latParam.Precision = 9;
                latParam.Scale = 6;

                latParam.Value = latitude.HasValue
                    ? (object)latitude.Value
                    : DBNull.Value;

                SqlParameter lonParam =
                    cmd.Parameters.Add(
                        "@DeliveryLongitude", SqlDbType.Decimal);

                lonParam.Precision = 9;
                lonParam.Scale = 6;

                lonParam.Value = longitude.HasValue
                    ? (object)longitude.Value
                    : DBNull.Value;

                return Convert.ToInt32(
                    cmd.ExecuteScalar());
            }
        }

        private void InsertOrderItem(
            SqlConnection con,
            SqlTransaction transaction,
            int orderId,
            CartLine line)
        {
            const string query = @"
                INSERT INTO OrderItems
                    (OrderID, BookID, Quantity, UnitPrice)
                VALUES
                    (@OrderID, @BookID, @Quantity, @UnitPrice)";

            using (SqlCommand cmd =
                new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.Add(
                    "@OrderID", SqlDbType.Int)
                    .Value = orderId;

                cmd.Parameters.Add(
                    "@BookID", SqlDbType.Int)
                    .Value = line.BookID;

                cmd.Parameters.Add(
                    "@Quantity", SqlDbType.Int)
                    .Value = line.Quantity;

                SqlParameter priceParameter =
                    cmd.Parameters.Add(
                        "@UnitPrice", SqlDbType.Decimal);

                priceParameter.Value = line.UnitPrice;
                priceParameter.Precision = 10;
                priceParameter.Scale = 2;

                cmd.ExecuteNonQuery();
            }
        }

        private void DeductStock(
            SqlConnection con,
            SqlTransaction transaction,
            CartLine line)
        {
            const string query = @"
                UPDATE Books
                SET StockQuantity =
                    StockQuantity - @Quantity
                WHERE BookID = @BookID
                AND IsActive = 1
                AND StockQuantity >= @Quantity";

            using (SqlCommand cmd =
                new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.Add(
                    "@BookID", SqlDbType.Int)
                    .Value = line.BookID;

                cmd.Parameters.Add(
                    "@Quantity", SqlDbType.Int)
                    .Value = line.Quantity;

                int affectedRows = cmd.ExecuteNonQuery();

                if (affectedRows != 1)
                {
                    throw new CheckoutException(
                        "Book '" + line.Title +
                         "' is unavailable or has insufficient stock. " +
                         "Please update your cart.");
                }
            }
        }

        private void InsertPayment(
            SqlConnection con,
            SqlTransaction transaction,
            int orderId)
        {
            const string query = @"
                INSERT INTO Payments
                    (OrderID, PaymentMethod, PaymentStatus)
                VALUES
                    (@OrderID, 'COD', 'Unpaid')";

            using (SqlCommand cmd =
                new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.Add(
                    "@OrderID", SqlDbType.Int)
                    .Value = orderId;

                cmd.ExecuteNonQuery();
            }
        }

        private void ClearCart(
            SqlConnection con,
            SqlTransaction transaction,
            int userId)
        {
            const string query = @"
                DELETE FROM CartItems
                WHERE UserID = @UserID";

            using (SqlCommand cmd =
                new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.Add(
                    "@UserID", SqlDbType.Int)
                    .Value = userId;

                cmd.ExecuteNonQuery();
            }
        }

        private void PrefillDeliveryInfo(
            UserAccount customer)
        {
            txtFullName.Text =
                customer.FullName ?? string.Empty;

            string savedPhone =
                (customer.Phone ?? string.Empty).Trim();

            string compactPhone =
                Regex.Replace(
                    savedPhone,
                    @"[\s()\-]",
                    "");

            string[] prefixes =
            {
                "+977", "+971", "+61",
                "+44", "+91", "+1"
            };

            if (compactPhone.StartsWith("+"))
            {
                foreach (string prefix in prefixes)
                {
                    if (compactPhone.StartsWith(
                        prefix,
                        StringComparison.Ordinal))
                    {
                        ddlCountryCode.SelectedValue =
                            prefix;

                        compactPhone =
                            compactPhone.Substring(
                                prefix.Length);

                        break;
                    }
                }
            }

            txtPhone.Text = compactPhone;

            txtAddress.Text =
                customer.Address ?? string.Empty;
        }

        private void LoadOrderSummary()
        {
            DataTable cart = GetCartItems();

            decimal total = 0m;

            foreach (DataRow row in cart.Rows)
            {
                total += Convert.ToDecimal(
                    row["Subtotal"]);
            }

            gvSummary.DataSource = cart;
            gvSummary.DataBind();

            lblTotal.Text = total.ToString("C2");

            bool hasItems = cart.Rows.Count > 0;

            CheckoutPanel.Visible = hasItems;
            EmptyCartPanel.Visible = !hasItems;
            btnPlaceOrder.Enabled = hasItems;
        }

        private DataTable GetCartItems()
        {
            DataTable cart = new DataTable();

            const string query = @"
                SELECT
                    c.CartItemID,
                    b.Title,
                    b.Price,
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

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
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

            return cart;
        }

        private static decimal? ParseCoordinate(
            string input,
            decimal minimum,
            decimal maximum)
        {
            decimal value;

            if (!decimal.TryParse(
                input,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out value) ||
                value < minimum ||
                value > maximum)
            {
                return null;
            }

            return Math.Round(value, 6);
        }

        private void IssueCheckoutToken()
        {
            string token =
                Guid.NewGuid().ToString("N");

            Session[CheckoutTokenSessionKey] = token;
            hfCheckoutToken.Value = token;
        }

        private void AllowRetry()
        {
            try
            {
                IssueCheckoutToken();
                LoadOrderSummary();
            }
            catch (Exception)
            {
                CheckoutPanel.Visible = false;
                EmptyCartPanel.Visible = false;
            }
        }

        private void DenyCheckout()
        {
            Response.TrySkipIisCustomErrors = true;
            Response.StatusCode = 403;

            ShowError(
                "Only customer accounts can use checkout.");

            CheckoutPanel.Visible = false;
            EmptyCartPanel.Visible = false;
        }

        private void ShowError(string message)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass =
                "alert alert-danger d-block";
        }

        private void RedirectToLogin()
        {
            Response.Redirect(
                "~/Login.aspx?ReturnUrl=" +
                HttpUtility.UrlEncode(
                    Request.RawUrl),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }

        private sealed class CartLine
        {
            public int BookID { get; set; }
            public string Title { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public int StockQuantity { get; set; }
        }

        private sealed class CheckoutException : Exception
        {
            public CheckoutException(string message)
                : base(message)
            {
            }
        }
    }
}
