using System;
using System.Web.UI;
using BookNest.Data;
using BookNest.Security;

namespace BookNest
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (User.Identity.IsAuthenticated)
                {
                    Response.Redirect("~/Profile.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                if (!string.IsNullOrEmpty(Request.QueryString["registered"]))
                {
                    ShowStatus("Registration successful. Please sign in with your new account.");
                }
                else if (!string.IsNullOrEmpty(Request.QueryString["loggedOut"]))
                {
                    ShowStatus("You have been signed out.");
                }
            }
        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string email = EmailBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(email) || email.Length > 150)
            {
                ShowError("Invalid email or password.");
                return;
            }

            try
            {
                UserRepository repository = new UserRepository();
                UserAccount user = repository.FindByEmail(email);

                if (user == null || !PasswordHasher.VerifyPassword(PasswordBox.Text, user.PasswordHash))
                {
                    ShowError("Invalid email or password.");
                    return;
                }

                if (user.Role != "Customer" && user.Role != "Admin")
                {
                    ShowError("This account is not allowed to sign in.");
                    return;
                }

                FormsAuthService.SignIn(user, RememberMeBox.Checked);

                string returnUrl = Request.QueryString["ReturnUrl"];
                if (IsSafeLocalReturnUrl(returnUrl))
                {
                    Response.Redirect(returnUrl, false);
                }
                else
                {
                    Response.Redirect("~/Profile.aspx", false);
                }

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception)
            {
                ShowError("We could not sign you in right now. Please try again.");
            }
        }

        private static bool IsSafeLocalReturnUrl(string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(returnUrl))
            {
                return false;
            }

            if (!returnUrl.StartsWith("/", StringComparison.Ordinal))
            {
                return false;
            }

            return !returnUrl.StartsWith("//", StringComparison.Ordinal)
                && !returnUrl.StartsWith("/\\", StringComparison.Ordinal);
        }

        private void ShowStatus(string message)
        {
            StatusLabel.Text = Server.HtmlEncode(message);
            StatusPanel.Visible = true;
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text = Server.HtmlEncode(message);
            ErrorPanel.Visible = true;
        }
    }
}
