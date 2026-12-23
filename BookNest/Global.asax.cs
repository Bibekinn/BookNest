using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace BookNest
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;
            if (context == null || context.User == null || !context.User.Identity.IsAuthenticated)
            {
                return;
            }

            FormsIdentity identity = context.User.Identity as FormsIdentity;
            if (identity == null)
            {
                return;
            }

            string role = identity.Ticket.UserData;
            string[] roles = string.IsNullOrWhiteSpace(role)
                ? new string[0]
                : new string[] { role };

            context.User = new GenericPrincipal(identity, roles);
        }
    }
}