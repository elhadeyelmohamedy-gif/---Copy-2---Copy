using BasetWeb.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BasetWeb.Services
{
    public class AuthService
    {
        private readonly ILogger<AuthService> _logger;
        private readonly List<User> _users;

        public AuthService(ILogger<AuthService> logger)
        {
            _logger = logger;
            
            // قائمة المستخدمين الافتراضية (في تطبيق حقيقي، ستكون هذه البيانات في قاعدة البيانات)
            _users = new List<User>
            {
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Password = HashPassword("admin123"), // تشفير كلمة المرور
                    FullName = "مدير النظام",
                    Email = "admin@example.com",
                    PhoneNumber = "0500000000",
                    Role = UserRole.Admin,
                    IsActive = true
                },
                new User
                {
                    Id = 2,
                    Username = "0511111111", // استخدام رقم الهاتف كاسم مستخدم
                    Password = HashPassword("customer123"), // تشفير كلمة المرور
                    FullName = "عميل نموذجي",
                    Email = "customer@example.com",
                    PhoneNumber = "0511111111",
                    Role = UserRole.Customer,
                    IsActive = true
                }
            };
        }

        // تشفير كلمة المرور
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        // دالة عامة لتشفير كلمة المرور (للاستخدام الخارجي)
        public string HashPasswordPublic(string password)
        {
            return HashPassword(password);
        }

        // التحقق من كلمة المرور
        private bool VerifyPassword(string password, string hashedPassword)
        {
            return HashPassword(password) == hashedPassword;
        }

        public async Task<User?> AuthenticateAsync(string username, string password, HttpContext httpContext)
        {
            // التحقق من اسم المستخدم وكلمة المرور
            var user = _users.FirstOrDefault(u => u.Username == username && VerifyPassword(password, u.Password) && u.IsActive);
            
            if (user == null)
            {
                _logger.LogWarning("محاولة تسجيل دخول فاشلة لاسم المستخدم: {Username}", username);
                return null;
            }

            // إنشاء مطالبات المستخدم (claims)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("FullName", user.FullName),
                new Claim("UserId", user.Id.ToString())
            };

            // إنشاء هوية المستخدم
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(3) // تنتهي صلاحية الجلسة بعد 3 ساعات
            };

            // تسجيل دخول المستخدم
            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // تحديث تاريخ آخر تسجيل دخول
            user.LastLoginDate = DateTime.Now;
            
            _logger.LogInformation("تم تسجيل دخول المستخدم: {Username} بنجاح", username);
            
            return user;
        }

        public async Task SignOutAsync(HttpContext httpContext)
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _logger.LogInformation("تم تسجيل خروج المستخدم بنجاح");
        }

        public User? GetUserByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username == username);
        }

        public List<User> GetAllUsers()
        {
            return _users;
        }

        // تسجيل مستخدم جديد بالهاتف
        public async Task<User?> RegisterUserAsync(UserRegistration registration, HttpContext httpContext)
        {
            // التحقق من عدم وجود المستخدم مسبقاً
            if (_users.Any(u => u.PhoneNumber == registration.PhoneNumber))
            {
                _logger.LogWarning("محاولة تسجيل مستخدم موجود مسبقاً برقم الهاتف: {PhoneNumber}", registration.PhoneNumber);
                return null;
            }

            // إنشاء مستخدم جديد
            var newUser = new User
            {
                Id = _users.Count + 1,
                Username = registration.PhoneNumber, // استخدام رقم الهاتف كاسم مستخدم
                Password = HashPassword(registration.Password),
                FullName = registration.FullName,
                Email = registration.Email,
                PhoneNumber = registration.PhoneNumber,
                Role = UserRole.Customer,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _users.Add(newUser);

            // تسجيل دخول المستخدم تلقائياً
            await SignInUserAsync(newUser, httpContext);

            _logger.LogInformation("تم تسجيل مستخدم جديد: {PhoneNumber}", registration.PhoneNumber);
            return newUser;
        }

        // تسجيل دخول المستخدم بالهاتف
        public async Task<User?> AuthenticateByPhoneAsync(string phoneNumber, string password, HttpContext httpContext)
        {
            var user = _users.FirstOrDefault(u => u.PhoneNumber == phoneNumber && VerifyPassword(password, u.Password) && u.IsActive);
            
            if (user == null)
            {
                _logger.LogWarning("محاولة تسجيل دخول فاشلة برقم الهاتف: {PhoneNumber}", phoneNumber);
                return null;
            }

            await SignInUserAsync(user, httpContext);
            return user;
        }

        // التحقق من وجود مستخدم برقم الهاتف
        public bool UserExistsByPhone(string phoneNumber)
        {
            return _users.Any(u => u.PhoneNumber == phoneNumber);
        }

        // الحصول على مستخدم برقم الهاتف
        public User? GetUserByPhone(string phoneNumber)
        {
            return _users.FirstOrDefault(u => u.PhoneNumber == phoneNumber);
        }

        // تسجيل دخول المستخدم
        private async Task SignInUserAsync(User user, HttpContext httpContext)
        {
            // إنشاء مطالبات المستخدم (claims)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("FullName", user.FullName),
                new Claim("UserId", user.Id.ToString()),
                new Claim("PhoneNumber", user.PhoneNumber)
            };

            // إنشاء هوية المستخدم
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24) // تنتهي صلاحية الجلسة بعد 24 ساعة
            };

            // تسجيل دخول المستخدم
            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // تحديث تاريخ آخر تسجيل دخول
            user.LastLoginDate = DateTime.Now;
            
            _logger.LogInformation("تم تسجيل دخول المستخدم: {Username} بنجاح", user.Username);
        }

        // تسجيل عميل جديد
        public async Task<(bool Success, string Message, Customer? Customer)> RegisterCustomerAsync(Customer customer, SqlDatabaseService sqlDbService)
        {
            try
            {
                _logger.LogInformation("بدء تسجيل عميل جديد: {PhoneNumber}, الاسم: {Name}", customer.PhoneNumber, customer.Name);

                // التحقق من وجود العميل مسبقاً
                var existingCustomer = await sqlDbService.GetCustomerByPhoneAsync(customer.PhoneNumber);
                if (existingCustomer != null)
                {
                    _logger.LogWarning("محاولة تسجيل عميل موجود مسبقاً: {PhoneNumber}", customer.PhoneNumber);
                    return (false, "رقم الهاتف مسجل مسبقاً", null);
                }

                // التحقق من صحة البيانات
                if (string.IsNullOrEmpty(customer.Name))
                {
                    _logger.LogWarning("اسم العميل فارغ: {PhoneNumber}", customer.PhoneNumber);
                    return (false, "اسم العميل مطلوب", null);
                }

                if (string.IsNullOrEmpty(customer.Password))
                {
                    _logger.LogWarning("كلمة المرور فارغة: {PhoneNumber}", customer.PhoneNumber);
                    return (false, "كلمة المرور مطلوبة", null);
                }

                // تشفير كلمة المرور
                _logger.LogInformation("تشفير كلمة المرور للعميل: {PhoneNumber}", customer.PhoneNumber);
                customer.Password = HashPassword(customer.Password);

                // إضافة العميل لقاعدة البيانات
                _logger.LogInformation("إضافة العميل لقاعدة البيانات: {PhoneNumber}", customer.PhoneNumber);
                var customerId = await sqlDbService.AddCustomerAsync(customer);
                customer.Id = customerId;

                _logger.LogInformation("تم تسجيل عميل جديد بنجاح: {PhoneNumber}, المعرف: {CustomerId}", customer.PhoneNumber, customerId);
                return (true, "تم التسجيل بنجاح", customer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تسجيل العميل: {PhoneNumber}", customer.PhoneNumber);
                return (false, $"حدث خطأ أثناء التسجيل: {ex.Message}", null);
            }
        }

        // تسجيل دخول العميل
        public async Task<(bool Success, string Message, Customer? Customer)> LoginCustomerAsync(string phoneNumber, string password, SqlDatabaseService sqlDbService)
        {
            try
            {
                // البحث عن العميل
                var customer = await sqlDbService.GetCustomerByPhoneAsync(phoneNumber);
                if (customer == null)
                {
                    return (false, "رقم الهاتف غير مسجل", null);
                }

                // التحقق من كلمة المرور (دعم كلمات المرور المشفرة وغير المشفرة)
                bool passwordValid = false;
                
                // أولاً: تحقق من كلمة المرور المشفرة
                if (VerifyPassword(password, customer.Password))
                {
                    passwordValid = true;
                }
                // ثانياً: تحقق من كلمة المرور غير المشفرة (للعملاء القدامى)
                else if (customer.Password == password)
                {
                    passwordValid = true;
                    // تحديث كلمة المرور لتصبح مشفرة
                    _logger.LogInformation("تحديث كلمة المرور لتصبح مشفرة للعميل: {PhoneNumber}", phoneNumber);
                    customer.Password = HashPassword(password);
                    // يمكن إضافة كود هنا لتحديث كلمة المرور في قاعدة البيانات
                }
                
                if (!passwordValid)
                {
                    return (false, "كلمة المرور غير صحيحة", null);
                }

                // التحقق من أن الحساب نشط
                if (!customer.IsActive)
                {
                    return (false, "الحساب غير نشط", null);
                }

                _logger.LogInformation("تم تسجيل دخول العميل: {PhoneNumber}", phoneNumber);
                return (true, "تم تسجيل الدخول بنجاح", customer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تسجيل دخول العميل: {PhoneNumber}", phoneNumber);
                return (false, "حدث خطأ أثناء تسجيل الدخول", null);
            }
        }

        // تسجيل دخول العميل في النظام
        public async Task SignInCustomerAsync(Customer customer, HttpContext httpContext)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, customer.PhoneNumber),
                new Claim(ClaimTypes.Role, "Customer"),
                new Claim("FullName", customer.Name),
                new Claim("CustomerId", customer.Id.ToString()),
                new Claim("PhoneNumber", customer.PhoneNumber),
                new Claim("Email", customer.Email ?? "")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
            };

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            _logger.LogInformation("تم تسجيل دخول العميل في النظام: {PhoneNumber}", customer.PhoneNumber);
        }
    }
}
