
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using BookNest.Data;

namespace BookNest
{
    public partial class Feedback : Page
    {
        private const string LastFeedbackSessionKey =
            "BookNestLastFeedbackTime";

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
            if (!IsPostBack &&
                User.Identity.IsAuthenticated)
            {
                try
                {
                    UserAccount customer =
                        new UserRepository().FindByEmail(
                            User.Identity.Name);

                    if (customer != null)
                    {
                        txtFullName.Text =
                            customer.FullName ?? "";

                        txtEmail.Text =
                            customer.Email ?? "";
                    }
                }
                catch (Exception)
                {
                    // Keep feedback available even
                    // when profile prefill fails.
                }
            }
        }

        protected void cvFeedbackLength_ServerValidate(
            object source,
            ServerValidateEventArgs args)
        {
            string message =
                (args.Value ?? "").Trim();

            args.IsValid =
                message.Length >= 10 &&
                message.Length <= 1000;
        }

        protected void btnSubmitFeedback_Click(
            object sender,
            EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string fullName =
                (txtFullName.Text ?? "").Trim();

            string email =
                (txtEmail.Text ?? "").Trim();

            string feedbackType =
                ddlFeedbackType.SelectedValue;

            string message =
                (txtFeedback.Text ?? "").Trim();

            // Simple hidden-field spam protection.
            if (!string.IsNullOrWhiteSpace(
                txtWebsite.Text))
            {
                ShowMessage(
                    "Unable to submit feedback.",
                    true);
                return;
            }

            if (fullName.Length < 1 ||
                fullName.Length > 100 ||
                email.Length < 3 ||
                email.Length > 150 ||
                !Regex.IsMatch(
                    email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ||
                message.Length < 10 ||
                message.Length > 1000)
            {
                ShowMessage(
                    "Please enter valid feedback details.",
                    true);
                return;
            }

            string[] allowedTypes =
            {
                "General",
                "Website",
                "Service",
                "Delivery",
                "Suggestion",
                "Complaint"
            };

            if (Array.IndexOf(
                allowedTypes,
                feedbackType) < 0)
            {
                ShowMessage(
                    "Please select a valid feedback category.",
                    true);
                return;
            }

            // Basic per-session submission cooldown.
            object lastValue =
                Session[LastFeedbackSessionKey];

            if (lastValue is DateTime)
            {
                DateTime lastSubmission =
                    (DateTime)lastValue;

                if ((DateTime.UtcNow -
                    lastSubmission).TotalSeconds < 60)
                {
                    ShowMessage(
                        "Please wait one minute before " +
                        "sending another feedback.",
                        true);
                    return;
                }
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
                        @FeedbackType,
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
                        "@FeedbackType",
                        SqlDbType.NVarChar,
                        30).Value = feedbackType;

                    cmd.Parameters.Add(
                        "@Message",
                        SqlDbType.NVarChar,
                        1000).Value = message;

                    con.Open();

                    cmd.ExecuteNonQuery();
                }

                Session[LastFeedbackSessionKey] =
                    DateTime.UtcNow;

                txtFeedback.Text = "";
                ddlFeedbackType.SelectedValue = "";

                ShowMessage(
                    "Thank you! Your feedback has " +
                    "been submitted successfully.",
                    false);
            }
            catch (Exception)
            {
                ShowMessage(
                    "Unable to submit feedback right now. " +
                    "Please try again later.",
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
