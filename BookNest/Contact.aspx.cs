
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookNest
{
    public partial class Contact : Page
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
        }

        protected void MessageLengthValidator_ServerValidate(
            object source,
            ServerValidateEventArgs args)
        {
            string message =
                (args.Value ?? string.Empty).Trim();

            args.IsValid =
                message.Length >= 10 &&
                message.Length <= 1000;
        }

        protected void SendButton_Click(object sender, EventArgs e)
        {
            SuccessPanel.Visible = false;
            ErrorPanel.Visible = false;

            if (!Page.IsValid)
            {
                return;
            }

            string fullName =
                (NameBox.Text ?? string.Empty).Trim();

            string email =
                (EmailBox.Text ?? string.Empty).Trim();

            string message =
                (MessageBox.Text ?? string.Empty).Trim();

            if (fullName.Length == 0 ||
                fullName.Length > 100 ||
                email.Length == 0 ||
                email.Length > 150 ||
                !Regex.IsMatch(
                    email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ||
                message.Length < 10 ||
                message.Length > 1000)
            {
                ShowError(
                    "Please enter valid contact information.");
                return;
            }

            try
            {
                const string query = @"
                    INSERT INTO dbo.Feedback
                    (
                        FullName,
                        Email,
                        FeedbackType,
                        Message
                    )
                    VALUES
                    (
                        @FullName,
                        @Email,
                        'General',
                        @Message
                    )";

                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@FullName",
                        SqlDbType.NVarChar,
                        100).Value = fullName;

                    cmd.Parameters.Add(
                        "@Email",
                        SqlDbType.NVarChar,
                        150).Value = email;

                    cmd.Parameters.Add(
                        "@Message",
                        SqlDbType.NVarChar,
                        1000).Value = message;

                    con.Open();

                    int saved = cmd.ExecuteNonQuery();

                    if (saved != 1)
                    {
                        ShowError(
                            "Unable to save your message.");
                        return;
                    }
                }

                SuccessPanel.Visible = true;

                NameBox.Text = string.Empty;
                EmailBox.Text = string.Empty;
                MessageBox.Text = string.Empty;
            }
            catch (Exception)
            {
                ShowError(
                    "We could not save your message right now. " +
                    "Please try again later.");
            }
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text =
                Server.HtmlEncode(message);

            ErrorPanel.Visible = true;
            SuccessPanel.Visible = false;
        }
    }
}
