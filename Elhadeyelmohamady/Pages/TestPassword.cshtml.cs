using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Services;

namespace BasetWeb.Pages
{
    public class TestPasswordModel : PageModel
    {
        private readonly AuthService _authService;

        public string Password { get; set; } = string.Empty;
        public string HashedPassword { get; set; } = string.Empty;

        public TestPasswordModel(AuthService authService)
        {
            _authService = authService;
        }

        public void OnGet()
        {
        }

        public void OnPost(string password)
        {
            Password = password ?? string.Empty;
            if (!string.IsNullOrEmpty(Password))
            {
                HashedPassword = _authService.HashPasswordPublic(Password);
            }
        }
    }
}