using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Models;
using BasetWeb.Services;
using System.ComponentModel.DataAnnotations;

namespace BasetWeb.Pages
{
    public class PhoneLoginModel : PageModel
    {
        private readonly AuthService _authService;
        private readonly SqlDatabaseService _sqlDbService;
        private readonly ILogger<PhoneLoginModel> _logger;

        [BindProperty]
        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone(ErrorMessage = "يرجى إدخال رقم هاتف صحيح")]
        public string PhoneNumber { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون 6 أحرف على الأقل")]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public Customer NewCustomer { get; set; } = new Customer { Country = "المملكة العربية السعودية" };

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;
        public bool ShowRegistrationForm { get; set; } = false;
        public string? ReturnUrl { get; set; }

        [TempData]
        public string? TempMessage { get; set; }

        public PhoneLoginModel(AuthService authService, SqlDatabaseService sqlDbService, ILogger<PhoneLoginModel> logger)
        {
            _authService = authService;
            _sqlDbService = sqlDbService;
            _logger = logger;
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
            
            // إذا كان المستخدم مسجل دخوله بالفعل، قم بتوجيهه إلى الصفحة الرئيسية
            if (User.Identity?.IsAuthenticated == true)
            {
                Response.Redirect(returnUrl ?? "/");
            }

            if (!string.IsNullOrEmpty(TempMessage))
            {
                SuccessMessage = TempMessage;
            }
        }

        // التحقق من وجود رقم الهاتف
        public async Task<IActionResult> OnPostCheckPhoneAsync()
        {
            if (string.IsNullOrEmpty(PhoneNumber))
            {
                ErrorMessage = "يرجى إدخال رقم الهاتف";
                return Page();
            }

            try
            {
                // التحقق من وجود العميل في قاعدة البيانات
                var existingCustomer = await _sqlDbService.GetCustomerByPhoneAsync(PhoneNumber);
                
                if (existingCustomer != null)
                {
                    // العميل موجود - عرض نموذج تسجيل الدخول
                    ShowRegistrationForm = false;
                    SuccessMessage = "تم العثور على حسابك! يرجى إدخال كلمة المرور.";
                }
                else
                {
                    // عميل جديد - عرض نموذج التسجيل
                    ShowRegistrationForm = true;
                    NewCustomer.PhoneNumber = PhoneNumber;
                    SuccessMessage = "مرحباً بك! يرجى إكمال بياناتك لإنشاء حساب جديد.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في التحقق من رقم الهاتف: {PhoneNumber}", PhoneNumber);
                ErrorMessage = "حدث خطأ أثناء التحقق من رقم الهاتف";
            }

            return Page();
        }

        // تسجيل عميل جديد
        public async Task<IActionResult> OnPostRegisterAsync()
        {
            ShowRegistrationForm = true;
            
            _logger.LogInformation("بدء تسجيل عميل جديد: {PhoneNumber}", NewCustomer.PhoneNumber);
            
            // طباعة جميع البيانات المرسلة
            _logger.LogInformation("البيانات المرسلة - الهاتف: {Phone}, الاسم: {Name}, كلمة المرور: {HasPassword}", 
                NewCustomer.PhoneNumber, NewCustomer.Name, !string.IsNullOrEmpty(NewCustomer.Password));

            // التحقق اليدوي من البيانات المطلوبة
            if (string.IsNullOrEmpty(NewCustomer.PhoneNumber))
            {
                ErrorMessage = "رقم الهاتف مطلوب";
                return Page();
            }

            if (string.IsNullOrEmpty(NewCustomer.Name))
            {
                ErrorMessage = "اسم العميل مطلوب";
                return Page();
            }

            if (string.IsNullOrEmpty(NewCustomer.Password))
            {
                ErrorMessage = "كلمة المرور مطلوبة";
                return Page();
            }

            if (NewCustomer.Password.Length < 6)
            {
                ErrorMessage = "كلمة المرور يجب أن تكون 6 أحرف على الأقل";
                return Page();
            }

            // تسجيل أخطاء النموذج للمراجعة
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("بيانات النموذج غير صحيحة للعميل: {PhoneNumber}", NewCustomer.PhoneNumber);
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    if (state != null && state.Errors.Count > 0)
                    {
                        foreach (var error in state.Errors)
                        {
                            _logger.LogWarning("خطأ في الحقل {Field}: {Error}", key, error.ErrorMessage);
                        }
                    }
                }
                // لا نرجع هنا، نكمل العملية
            }

            try
            {
                _logger.LogInformation("استدعاء خدمة تسجيل العميل: {PhoneNumber}", NewCustomer.PhoneNumber);
                var result = await _authService.RegisterCustomerAsync(NewCustomer, _sqlDbService);
                
                if (!result.Success)
                {
                    _logger.LogWarning("فشل في تسجيل العميل: {PhoneNumber}, الرسالة: {Message}", NewCustomer.PhoneNumber, result.Message);
                    ErrorMessage = result.Message;
                    return Page();
                }

                _logger.LogInformation("تم تسجيل العميل بنجاح: {PhoneNumber}", NewCustomer.PhoneNumber);

                // تسجيل دخول العميل تلقائياً بعد التسجيل
                await _authService.SignInCustomerAsync(result.Customer!, HttpContext);
                
                SuccessMessage = $"مرحباً {result.Customer!.Name}! تم إنشاء حسابك بنجاح.";
                TempMessage = SuccessMessage;

                return LocalRedirect(ReturnUrl ?? "/Catalog");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تسجيل العميل: {PhoneNumber}", NewCustomer.PhoneNumber);
                ErrorMessage = $"حدث خطأ أثناء إنشاء الحساب: {ex.Message}";
                return Page();
            }
        }

        // تسجيل دخول العميل
        public async Task<IActionResult> OnPostLoginAsync()
        {
            if (string.IsNullOrEmpty(PhoneNumber) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "يرجى إدخال رقم الهاتف وكلمة المرور";
                return Page();
            }

            try
            {
                var result = await _authService.LoginCustomerAsync(PhoneNumber, Password, _sqlDbService);
                
                if (!result.Success)
                {
                    ErrorMessage = result.Message;
                    return Page();
                }

                // تسجيل دخول العميل في النظام
                await _authService.SignInCustomerAsync(result.Customer!, HttpContext);
                
                _logger.LogInformation("تم تسجيل دخول العميل {PhoneNumber} بنجاح", PhoneNumber);

                return LocalRedirect(ReturnUrl ?? "/Catalog");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تسجيل دخول العميل: {PhoneNumber}", PhoneNumber);
                ErrorMessage = "حدث خطأ أثناء تسجيل الدخول";
                return Page();
            }
        }
    }
}