using System;
using System.Data.SqlClient;
using System.Web.UI;
using BookNest.Data;
using BookNest.Security;

namespace BookNest
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Profile.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void RegisterButton_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string fullName = FullNameBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string address = AddressBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                ShowError("Please complete all required fields.");
                return;
            }

            if (fullName.Length > 100 || email.Length > 150 || phone.Length > 20 || address.Length > 255)
            {
                ShowError("One or more fields are longer than allowed.");
                return;
            }

            try
            {
                UserRepository repository = new UserRepository();
                if (repository.EmailExists(email))
                {
                    ShowError("An account with this email address already exists.");
                    return;
                }

                string passwordHash = PasswordHasher.HashPassword(PasswordBox.Text);
                repository.CreateCustomer(fullName, email, passwordHash, phone, address);

                Response.Redirect("~/Login.aspx?registered=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    ShowError("An account with this email address already exists.");
                }
                else
                {
                    ShowError("We could not create your account right now. Please try again.");
                }
            }
            catch (Exception)
            {
                ShowError("We could not create your account right now. Please try again.");
            }
        }

        private void ShowError(string message)
        {
            MessageLabel.Text = Server.HtmlEncode(message);
            MessagePanel.Visible = true;
        }
    }
}
