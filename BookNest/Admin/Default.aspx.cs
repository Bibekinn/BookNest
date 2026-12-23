using System;
using System.Web.UI;
using BookNest.Data;
using BookNest.Security;

namespace BookNest.Admin
{
    public partial class AdminDashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AdminAuthorization.EnsureAdmin(this))
            {
                return;
            }

            if (IsPostBack)
            {
                return;
            }

            try
            {
                BookCountLabel.Text = new BookRepository().Count().ToString();
                CategoryCountLabel.Text = new CategoryRepository().Count().ToString();
            }
            catch (Exception)
            {
                ErrorLabel.Text = Server.HtmlEncode("We could not load the dashboard totals right now. Please try again.");
                ErrorPanel.Visible = true;
            }
        }
    }
}
