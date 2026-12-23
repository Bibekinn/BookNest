using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using BookNest.Data;
using BookNest.Security;

namespace BookNest
{
    public partial class Profile : Page
    {
        private UserRepository _repository;
        private UserAccount _currentUser;

        private string ProfileUploadDirectory
        {
            get { return Server.MapPath(ProfilePhotoStorage.UploadFolder); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                RedirectToLogin();
                return;
            }

            if (!User.IsInRole("Customer") && !User.IsInRole("Admin"))
            {
                FormsAuthService.SignOut();
                RedirectToLogin();
                return;
            }

            try
            {
                _repository = new UserRepository();
                _currentUser = _repository.FindByEmail(User.Identity.Name);
            }
            catch (Exception)
            {
                ShowError("We could not load your profile right now. Please try again.");
                return;
            }

            if (_currentUser == null || (_currentUser.Role != "Customer" && _currentUser.Role != "Admin"))
            {
                FormsAuthService.SignOut();
                _currentUser = null;
                RedirectToLogin();
                return;
            }

            if (!IsPostBack)
            {
                ClearMessages();
                BindProfile(_currentUser);
            }
        }

        protected void SaveProfileButton_Click(object sender, EventArgs e)
        {
            if (_repository == null || _currentUser == null || !Page.IsValid)
            {
                return;
            }

            string username = (UsernameBox.Text ?? string.Empty).Trim();
            string fullName = (FullNameBox.Text ?? string.Empty).Trim();
            string phone = (PhoneBox.Text ?? string.Empty).Trim();
            string address = (AddressBox.Text ?? string.Empty).Trim();

            if (!IsValidUsername(username))
            {
                ShowError("Please enter a username between 3 and 50 characters using letters, numbers, spaces, dots, underscores, or hyphens.");
                return;
            }

            if (fullName.Length == 0 || fullName.Length > 100)
            {
                ShowError("Please enter a full name of 100 characters or fewer.");
                return;
            }

            if (phone.Length > 20 ||
                (phone.Length > 0 && !Regex.IsMatch(phone, @"\A[0-9+\-\s()]{7,20}\z")))
            {
                ShowError("Please enter a valid phone number.");
                return;
            }

            if (address.Length > 255)
            {
                ShowError("Your address must be 255 characters or fewer.");
                return;
            }

            try
            {
                if (_repository.UsernameExists(username, _currentUser.UserID))
                {
                    ShowError("That username is already in use. Please choose another one.");
                    return;
                }

                string profileImageUrl = _currentUser.ProfileImageURL;
                string newlySavedImageUrl = null;

                try
                {
                    if (PhotoUpload.HasFile)
                    {
                        string uploadError;
                        if (!ProfilePhotoStorage.TrySave(
                            PhotoUpload.PostedFile,
                            ProfileUploadDirectory,
                            out newlySavedImageUrl,
                            out uploadError))
                        {
                            ShowError(uploadError);
                            return;
                        }

                        profileImageUrl = newlySavedImageUrl;
                    }
                    else if (RemovePhotoCheckBox.Checked)
                    {
                        profileImageUrl = null;
                    }

                    if (!_repository.UpdateProfile(
                        _currentUser.UserID,
                        username,
                        fullName,
                        phone,
                        address,
                        profileImageUrl))
                    {
                        TryDeleteProfilePhoto(newlySavedImageUrl);
                        ShowError("We could not save your profile right now. Please try again.");
                        return;
                    }

                    string previousImageUrl = _currentUser.ProfileImageURL;
                    if (!string.IsNullOrWhiteSpace(previousImageUrl) &&
                        !string.Equals(previousImageUrl, profileImageUrl, StringComparison.OrdinalIgnoreCase) &&
                        !_repository.IsProfileImagePathInUse(previousImageUrl, _currentUser.UserID))
                    {
                        TryDeleteProfilePhoto(previousImageUrl);
                    }

                    UserAccount refreshedUser = _repository.FindByEmail(_currentUser.Email);
                    if (refreshedUser != null)
                    {
                        _currentUser = refreshedUser;
                        BindProfile(refreshedUser);
                    }

                    SiteMaster master = Page.Master as SiteMaster;
                    if (master != null)
                    {
                        master.RefreshAccountNav();
                    }

                    ShowSuccess("Your profile has been updated.");
                }
                catch (SqlException ex)
                {
                    TryDeleteProfilePhoto(newlySavedImageUrl);

                    bool usernameConflict =
                        (ex.Number == 2601 || ex.Number == 2627) &&
                        ex.Message.IndexOf("UX_Users_Username", StringComparison.OrdinalIgnoreCase) >= 0;

                    ShowError(usernameConflict
                        ? "That username is already in use. Please choose another one."
                        : "We could not save your profile right now. Please try again.");
                }
                catch (Exception)
                {
                    TryDeleteProfilePhoto(newlySavedImageUrl);
                    ShowError("We could not save your profile right now. Please try again.");
                }
            }
            catch (Exception)
            {
                ShowError("We could not save your profile right now. Please try again.");
            }
        }

        protected void ChangePasswordButton_Click(object sender, EventArgs e)
        {
            if (_repository == null || _currentUser == null || !Page.IsValid)
            {
                return;
            }

            string currentPassword = CurrentPasswordBox.Text ?? string.Empty;
            string newPassword = NewPasswordBox.Text ?? string.Empty;
            string confirmPassword = ConfirmPasswordBox.Text ?? string.Empty;

            if (!PasswordHasher.VerifyPassword(currentPassword, _currentUser.PasswordHash))
            {
                ShowError("Your current password is incorrect.");
                return;
            }

            if (!IsValidPassword(newPassword))
            {
                ShowError("Use at least 8 characters, including a letter and a number.");
                return;
            }

            if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
            {
                ShowError("The new passwords do not match.");
                return;
            }

            try
            {
                string passwordHash = PasswordHasher.HashPassword(newPassword);
                if (!_repository.UpdatePassword(_currentUser.UserID, passwordHash))
                {
                    ShowError("We could not change your password right now. Please try again.");
                    return;
                }

                _currentUser.PasswordHash = passwordHash;
                CurrentPasswordBox.Text = string.Empty;
                NewPasswordBox.Text = string.Empty;
                ConfirmPasswordBox.Text = string.Empty;
                ShowSuccess("Your password has been changed.");
            }
            catch (Exception)
            {
                ShowError("We could not change your password right now. Please try again.");
            }
        }

        private void BindProfile(UserAccount user)
        {
            UsernameBox.Text = string.IsNullOrWhiteSpace(user.Username)
                ? user.DisplayName
                : user.Username;
            FullNameBox.Text = user.FullName;
            PhoneBox.Text = user.Phone;
            AddressBox.Text = user.Address;
            EmailLabel.Text = Server.HtmlEncode(user.Email);
            RoleLabel.Text = Server.HtmlEncode(user.Role);
            CreatedAtLabel.Text = user.CreatedAt.ToString("MMMM d, yyyy");

            ProfilePhotoImage.ImageUrl = ProfilePhotoStorage.GetDisplayUrl(user.ProfileImageURL);
            ProfilePhotoImage.AlternateText = Server.HtmlEncode(user.DisplayName + " profile photo");

            bool hasPhoto = !string.IsNullOrWhiteSpace(user.ProfileImageURL);
            RemovePhotoCheckBox.Checked = false;
            RemovePhotoCheckBox.Visible = hasPhoto;
            RemovePhotoLabel.Visible = hasPhoto;

            AdminPanel.Visible = user.Role == "Admin";
        }

        private static bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username, @"\A[A-Za-z0-9][A-Za-z0-9._ -]{1,48}[A-Za-z0-9]\z");
        }

        private static bool IsValidPassword(string password)
        {
            return !string.IsNullOrEmpty(password) &&
                password.Length <= 128 &&
                Regex.IsMatch(password, @"\A(?=.*[A-Za-z])(?=.*\d).{8,128}\z");
        }

        private void TryDeleteProfilePhoto(string imagePath)
        {
            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                ProfilePhotoStorage.TryDelete(imagePath, ProfileUploadDirectory);
            }
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text = Server.HtmlEncode(message);
            ErrorPanel.Visible = true;
            SuccessPanel.Visible = false;
        }

        private void ShowSuccess(string message)
        {
            SuccessLabel.Text = Server.HtmlEncode(message);
            SuccessPanel.Visible = true;
            ErrorPanel.Visible = false;
        }

        private void ClearMessages()
        {
            ErrorPanel.Visible = false;
            ErrorLabel.Text = string.Empty;
            SuccessPanel.Visible = false;
            SuccessLabel.Text = string.Empty;
        }

        private void RedirectToLogin()
        {
            string returnUrl = Request.RawUrl;
            Response.Redirect("~/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(returnUrl), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
