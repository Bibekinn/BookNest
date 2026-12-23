using System;

namespace BookNest.Data
{
    public class UserAccount
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string ProfileImageURL { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }

        public string DisplayName
        {
            get
            {
                return string.IsNullOrWhiteSpace(Username) ? FullName : Username;
            }
        }
    }
}
