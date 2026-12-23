using System.Web;
using System.Web.UI;

namespace BookNest.Security
{
    public static class AdminAuthorization
    {
        public static bool EnsureAdmin(Page page)
        {
            if (!page.User.Identity.IsAuthenticated)
            {
                string returnUrl = HttpUtility.UrlEncode(page.Request.RawUrl);
                page.Response.Redirect("~/Login.aspx?ReturnUrl=" + returnUrl, false);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return false;
            }

            if (!page.User.IsInRole("Admin"))
            {
                page.Response.Redirect("~/Profile.aspx", false);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return false;
            }

            return true;
        }
    }
}
