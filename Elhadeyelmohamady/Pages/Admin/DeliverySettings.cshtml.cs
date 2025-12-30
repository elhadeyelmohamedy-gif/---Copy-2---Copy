using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace BasetWeb.Pages.Admin
{
    [Authorize]
    public class DeliverySettingsModel : PageModel
    {
        private readonly DeliverySettingsService _deliveryService;
        private readonly ILogger<DeliverySettingsModel> _logger;

        [BindProperty]
        public bool DeliveryEnabled { get; set; } = true;

        [BindProperty]
        [Required(ErrorMessage = "رسوم التوصيل الافتراضية مطلوبة")]
        [Range(0, 10000, ErrorMessage = "رسوم التوصيل يجب أن تكون بين 0 و 10000")]
        [Display(Name = "رسوم التوصيل الافتراضية")]
        public decimal DefaultDeliveryFee { get; set; } = 50m;

        [BindProperty]
        [Required(ErrorMessage = "الحد الأدنى للتوصيل المجاني مطلوب")]
        [Range(0, 100000, ErrorMessage = "الحد الأدنى يجب أن يكون بين 0 و 100000")]
        [Display(Name = "الحد الأدنى للتوصيل المجاني")]
        public decimal MinOrderForFreeDelivery { get; set; } = 1000m;

        [BindProperty]
        [Required(ErrorMessage = "تنويه رسوم التوصيل مطلوب")]
        [StringLength(500, ErrorMessage = "التنويه يجب أن يكون أقل من 500 حرف")]
        [Display(Name = "تنويه رسوم التوصيل")]
        public string DeliveryNotice { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "رسالة التواصل مطلوبة")]
        [StringLength(300, ErrorMessage = "رسالة التواصل يجب أن تكون أقل من 300 حرف")]
        [Display(Name = "رسالة التواصل")]
        public string ContactForDelivery { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        [TempData]
        public string? TempMessage { get; set; }

        public DeliverySettingsModel(DeliverySettingsService deliveryService, ILogger<DeliverySettingsModel> logger)
        {
            _deliveryService = deliveryService;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            await LoadSettingsAsync();

            if (!string.IsNullOrEmpty(TempMessage))
            {
                SuccessMessage = TempMessage;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "يرجى تصحيح الأخطاء في النموذج";
                return Page();
            }

            try
            {
                // تحديث جميع الإعدادات
                var updateTasks = new List<Task<bool>>
                {
                    _deliveryService.UpdateSettingAsync("DeliveryEnabled", DeliveryEnabled.ToString().ToLower()),
                    _deliveryService.UpdateSettingAsync("DefaultDeliveryFee", DefaultDeliveryFee.ToString()),
                    _deliveryService.UpdateSettingAsync("MinOrderForFreeDelivery", MinOrderForFreeDelivery.ToString()),
                    _deliveryService.UpdateSettingAsync("DeliveryNotice", DeliveryNotice),
                    _deliveryService.UpdateSettingAsync("ContactForDelivery", ContactForDelivery)
                };

                var results = await Task.WhenAll(updateTasks);

                if (results.All(r => r))
                {
                    _logger.LogInformation("تم تحديث إعدادات التوصيل بنجاح");
                    TempMessage = "تم حفظ إعدادات التوصيل بنجاح";
                    return RedirectToPage();
                }
                else
                {
                    ErrorMessage = "حدث خطأ أثناء حفظ بعض الإعدادات";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في حفظ إعدادات التوصيل");
                ErrorMessage = "حدث خطأ أثناء حفظ الإعدادات";
                return Page();
            }
        }

        private async Task LoadSettingsAsync()
        {
            try
            {
                DeliveryEnabled = await _deliveryService.IsDeliveryEnabledAsync();
                DefaultDeliveryFee = await _deliveryService.GetDefaultDeliveryFeeAsync();
                MinOrderForFreeDelivery = await _deliveryService.GetMinOrderForFreeDeliveryAsync();
                DeliveryNotice = await _deliveryService.GetDeliveryNoticeAsync();
                ContactForDelivery = await _deliveryService.GetContactForDeliveryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في جلب إعدادات التوصيل");
                ErrorMessage = "حدث خطأ أثناء جلب الإعدادات";
                
                // استخدام القيم الافتراضية
                DeliveryEnabled = true;
                DefaultDeliveryFee = 50m;
                MinOrderForFreeDelivery = 1000m;
                DeliveryNotice = "رسوم التوصيل تختلف حسب المنطقة والكمية. سيتم تحديد الرسوم عند تأكيد الطلب.";
                ContactForDelivery = "للاستفسار عن رسوم التوصيل، يرجى التواصل معنا.";
            }
        }
    }
}
