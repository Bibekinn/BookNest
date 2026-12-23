
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookNest.Admin
{
    public partial class Feedback : Page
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

            if (!User.IsInRole("Admin"))
            {
                Response.StatusCode = 403;
                Response.TrySkipIisCustomErrors = true;

                pnlFeedback.Visible = false;

                ShowMessage(
                    "Access denied. Admin accounts only.",
                    true);

                return;
            }

            if (!IsPostBack)
            {
                LoadFeedback();
            }
        }

        private void LoadFeedback()
        {
            try
            {
                DataTable feedback = new DataTable();

                const string query = @"
                    SELECT
                        FeedbackID,
                        FullName,
                        Email,
                        FeedbackType,
                        Message,
                        SubmittedAt,
                        IsRead
                    FROM dbo.Feedback
                    ORDER BY IsRead ASC,
                             SubmittedAt DESC,
                             FeedbackID DESC";

                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd))
                {
                    adapter.Fill(feedback);
                }

                gvFeedback.DataSource = feedback;
                gvFeedback.DataBind();

                lblTotalFeedback.Text =
                    feedback.Rows.Count.ToString();

                int unreadCount = 0;

                foreach (DataRow row in feedback.Rows)
                {
                    if (!Convert.ToBoolean(
                        row["IsRead"]))
                    {
                        unreadCount++;
                    }
                }

                lblUnreadFeedback.Text =
                    unreadCount.ToString();

                pnlFeedback.Visible = true;
            }
            catch (Exception)
            {
                pnlFeedback.Visible = false;

                ShowMessage(
                    "Unable to load feedback.",
                    true);
            }
        }

        protected void gvFeedback_RowDataBound(
            object sender,
            GridViewRowEventArgs e)
        {
            if (e.Row.RowType !=
                DataControlRowType.DataRow)
            {
                return;
            }

            DataRowView data =
                e.Row.DataItem as DataRowView;

            if (data == null)
            {
                return;
            }

            bool isRead =
                Convert.ToBoolean(data["IsRead"]);

            Label lblStatus =
                e.Row.FindControl("lblStatus")
                as Label;

            Button btnMarkRead =
                e.Row.FindControl("btnMarkRead")
                as Button;

            if (lblStatus != null)
            {
                lblStatus.Text = isRead
                    ? "Read"
                    : "Unread";
            }

            if (btnMarkRead != null)
            {
                btnMarkRead.Enabled = !isRead;

                if (isRead)
                {
                    btnMarkRead.Text =
                        "Already Read";

                    btnMarkRead.CssClass =
                        "btn btn-sm btn-secondary";
                }
            }
        }

        protected void gvFeedback_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (!User.Identity.IsAuthenticated ||
                !User.IsInRole("Admin"))
            {
                return;
            }

            if (e.CommandName != "MarkRead")
            {
                return;
            }

            int rowIndex;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out rowIndex))
            {
                ShowMessage(
                    "Invalid feedback.",
                    true);
                return;
            }

            if (rowIndex < 0 ||
                rowIndex >= gvFeedback.Rows.Count)
            {
                ShowMessage(
                    "Invalid feedback.",
                    true);
                return;
            }

            int feedbackId =
                Convert.ToInt32(
                    gvFeedback.DataKeys[
                        rowIndex].Value);

            MarkFeedbackRead(feedbackId);
        }

        private void MarkFeedbackRead(int feedbackId)
        {
            try
            {
                const string query = @"
                    UPDATE dbo.Feedback
                    SET IsRead = 1
                    WHERE FeedbackID = @FeedbackID
                      AND IsRead = 0";

                int updated;

                using (SqlConnection con =
                    new SqlConnection(ConnectionString))
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@FeedbackID",
                        SqlDbType.Int).Value = feedbackId;

                    con.Open();

                    updated = cmd.ExecuteNonQuery();
                }

                LoadFeedback();

                ShowMessage(
                    updated == 1
                        ? "Feedback marked as read."
                        : "Feedback was already read or not found.",
                    updated != 1);
            }
            catch (Exception)
            {
                ShowMessage(
                    "Unable to update feedback.",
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
