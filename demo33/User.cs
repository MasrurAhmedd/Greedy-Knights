namespace MASRUR
{
    public enum Role { Player, Admin, Moderator }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public Role UserRole { get; set; }
        public bool IsBanned { get; set; }

        public User(string username, string password, Role role)
        {
            Username = username;
            Password = password;
            UserRole = role;
            IsBanned = false;
        }
    }
}