
using System;
using System.Web.UI;
using BookNest.Data;
using BookNest.Security;

namespace BookNest
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            RefreshAccountNav();
        }

        public void RefreshAccountNav()
        {
            bool loggedIn =
                Context != null &&
                Context.User != null &&
                Context.User.Identity.IsAuthenticated;

            bool isAdmin =
                loggedIn &&
                Context.User.IsInRole("Admin");

            bool isCustomer =
                loggedIn &&
                Context.User.IsInRole("Customer");

            // Desktop navigation
            AuthenticatedNav.Visible = loggedIn;
            AdminNavPlaceholder.Visible = isAdmin;
            CustomerNavPlaceholder.Visible = isCustomer;

            // Mobile navigation
            CustomerMobileNav.Visible = isCustomer;
            AdminMobileNav.Visible = isAdmin;
            GuestMobileNav.Visible = !loggedIn;

            if (!loggedIn)
            {
                return;
            }

            string displayName =
                Context.User.Identity.Name;

            string imageUrl =
                ProfilePhotoStorage.PlaceholderImageUrl;

            try
            {
                UserAccount user =
                    new UserRepository().FindByEmail(
                        Context.User.Identity.Name);

                if (user != null)
                {
                    displayName = user.DisplayName;

                    imageUrl =
                        ProfilePhotoStorage.GetDisplayUrl(
                            user.ProfileImageURL);
                }
            }
            catch (Exception)
            {
                // Keep a fallback if profile data is unavailable.
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = "My Profile";
            }

            NavDisplayName.Text =
                Server.HtmlEncode(displayName);

            NavProfileImage.ImageUrl = imageUrl;

            NavProfileImage.AlternateText =
                displayName + " profile photo";
        }
    }
}
