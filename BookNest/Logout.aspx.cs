using System;
using System.Web.Security;
using System.Web.UI;

namespace BookNest
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            Response.Redirect("~/Login.aspx?loggedOut=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
