
using System;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using Microsoft.AspNet.FriendlyUrls;
using Microsoft.AspNet.FriendlyUrls.Resolvers;

namespace BookNest
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            var settings = new FriendlyUrlSettings();

            settings.AutoRedirectMode = RedirectMode.Permanent;

            // Keep friendly URLs, but disable automatic
            // switching to the old Site.Mobile.Master.
            routes.EnableFriendlyUrls(
                settings,
                new BookNestFriendlyUrlResolver());
        }
    }

    public class BookNestFriendlyUrlResolver
        : WebFormsFriendlyUrlResolver
    {
        protected override bool TrySetMobileMasterPage(
            HttpContextBase httpContext,
            Page page,
            string mobileSuffix)
        {
            // Use Site.Master for both desktop and mobile.
            // Bootstrap and Site.css handle responsiveness.
            return false;
        }
    }
}
