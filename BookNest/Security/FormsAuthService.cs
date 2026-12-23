using System;
using System.Web;
using System.Web.Security;
using BookNest.Data;

namespace BookNest.Security
{
    public static class FormsAuthService
    {
        public static void SignIn(UserAccount user, bool rememberMe)
        {
            DateTime issuedAt = DateTime.Now;
            DateTime expiresAt = rememberMe
                ? issuedAt.AddDays(30)
                : issuedAt.AddMinutes(FormsAuthentication.Timeout.TotalMinutes);

            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                1,
                user.Email,
                issuedAt,
                expiresAt,
                rememberMe,
                user.Role,
                FormsAuthentication.FormsCookiePath);

            string encryptedTicket = FormsAuthentication.Encrypt(ticket);
            HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
            {
                HttpOnly = true,
                Secure = FormsAuthentication.RequireSSL,
                Path = FormsAuthentication.FormsCookiePath,
                SameSite = SameSiteMode.Lax
            };

            if (rememberMe)
            {
                cookie.Expires = ticket.Expiration;
            }

            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        public static void SignOut()
        {
            FormsAuthentication.SignOut();
        }
    }
}
