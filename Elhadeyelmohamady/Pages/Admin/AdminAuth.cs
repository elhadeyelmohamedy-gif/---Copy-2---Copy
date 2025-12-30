
namespace BasetWeb.Auth
{
    public static class AdminAuth
    {
        public const string Username = "admin";
        public const string Password = "admin123";

        public static bool Validate(string user, string pass)
        {
            return user == Username && pass == Password;
        }
    }
}
