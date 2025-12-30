using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace BasetWeb.Pages.Admin
{
    public class AdminLoginModel : PageModel
    {
        private readonly ILogger<AdminLoginModel> _logger;

        [BindProperty]
        [Required(ErrorMessage = "اسم المستخدم مطلوب")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public AdminLoginModel(ILogger<AdminLoginModel> logger)
        {
            _logger = logger;
        }

        public IActionResult OnGet()
        {
            // إذا كان المستخدم مسجل دخول كمدير، توجيهه للوحة التحكم
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
            {
                return RedirectToPage("/Admin/Dashboard");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // التحقق من بيانات المدير
                if (IsValidAdmin(Username, Password))
                {
                    _logger.LogInformation("تسجيل دخول مدير ناجح: {Username}", Username);

                    // إنشاء claims للمدير
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, Username),
                        new Claim(ClaimTypes.Role, "Admin"),
                        new Claim("AdminLevel", GetAdminLevel(Username)),
                        new Claim("LoginTime", DateTime.Now.ToString())
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) // انتهاء الجلسة بعد 8 ساعات
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    // توجيه للوحة التحكم
                    return RedirectToPage("/Admin/Dashboard");
                }
                else
                {
                    _logger.LogWarning("محاولة دخول فاشلة للإدارة: {Username}", Username);
                    ErrorMessage = "اسم المستخدم أو كلمة المرور غير صحيحة";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تسجيل دخول المدير: {Username}", Username);
                ErrorMessage = "حدث خطأ أثناء تسجيل الدخول. يرجى المحاولة مرة أخرى.";
                return Page();
            }
        }

        private bool IsValidAdmin(string username, string password)
        {
            // قائمة المديرين المخولين (يمكن نقلها لقاعدة البيانات لاحقاً)
            var adminCredentials = new Dictionary<string, (string Password, string Level)>
            {
                { "admin", ("admin123", "SuperAdmin") },
                { "manager", ("manager123", "Manager") },
                { "supervisor", ("super123", "Supervisor") }
            };

            return adminCredentials.ContainsKey(username.ToLower()) && 
                   adminCredentials[username.ToLower()].Password == password;
        }

        private string GetAdminLevel(string username)
        {
            var adminLevels = new Dictionary<string, string>
            {
                { "admin", "SuperAdmin" },
                { "manager", "Manager" },
                { "supervisor", "Supervisor" }
            };

            return adminLevels.ContainsKey(username.ToLower()) ? 
                   adminLevels[username.ToLower()] : "Admin";
        }
    }
}