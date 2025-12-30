using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Models;
using BasetWeb.Services;
using System.Security.Claims;

namespace BasetWeb.Pages
{
    public class CartModel : PageModel
    {
        private readonly CartService _cartService;
        private readonly DeliverySettingsService _deliveryService;
        private readonly ILogger<CartModel> _logger;

        public Cart Cart { get; set; } = new Cart();
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;
        public string DeliveryNotice { get; set; } = string.Empty;
        public string ContactForDelivery { get; set; } = string.Empty;
        public bool IsDeliveryEnabled { get; set; } = true;
        public decimal MinOrderForFreeDelivery { get; set; } = 1000m;

        [TempData]
        public string? TempMessage { get; set; }

        public CartModel(CartService cartService, DeliverySettingsService deliveryService, ILogger<CartModel> logger)
        {
            _cartService = cartService;
            _deliveryService = deliveryService;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            LoadCart();
            await LoadDeliverySettingsAsync();

            if (!string.IsNullOrEmpty(TempMessage))
            {
                SuccessMessage = TempMessage;
            }
        }

        public async Task<IActionResult> OnPostUpdateQuantityAsync(int productId, int quantity)
        {
            var phoneNumber = GetUserPhoneNumber();
            if (string.IsNullOrEmpty(phoneNumber))
            {
                ErrorMessage = "يجب تسجيل الدخول لتعديل السلة";
                LoadCart();
                await LoadDeliverySettingsAsync();
                return Page();
            }

            try
            {
                _cartService.UpdateCartItem(phoneNumber, productId, quantity);
                SuccessMessage = "تم تحديث الكمية بنجاح";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تحديث كمية المنتج {ProductId}", productId);
                ErrorMessage = "حدث خطأ أثناء تحديث الكمية";
            }

            LoadCart();
            await LoadDeliverySettingsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostRemoveItemAsync(int productId)
        {
            var phoneNumber = GetUserPhoneNumber();
            if (string.IsNullOrEmpty(phoneNumber))
            {
                ErrorMessage = "يجب تسجيل الدخول لتعديل السلة";
                LoadCart();
                await LoadDeliverySettingsAsync();
                return Page();
            }

            try
            {
                _cartService.RemoveFromCart(phoneNumber, productId);
                SuccessMessage = "تم حذف المنتج من السلة";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في حذف المنتج {ProductId} من السلة", productId);
                ErrorMessage = "حدث خطأ أثناء حذف المنتج";
            }

            LoadCart();
            await LoadDeliverySettingsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostClearCartAsync()
        {
            var phoneNumber = GetUserPhoneNumber();
            if (string.IsNullOrEmpty(phoneNumber))
            {
                ErrorMessage = "يجب تسجيل الدخول لمسح السلة";
                LoadCart();
                await LoadDeliverySettingsAsync();
                return Page();
            }

            try
            {
                _cartService.ClearCart(phoneNumber);
                SuccessMessage = "تم مسح السلة بالكامل";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في مسح السلة للمستخدم {PhoneNumber}", phoneNumber);
                ErrorMessage = "حدث خطأ أثناء مسح السلة";
            }

            LoadCart();
            await LoadDeliverySettingsAsync();
            return Page();
        }

        private void LoadCart()
        {
            var phoneNumber = GetUserPhoneNumber();
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                Cart = _cartService.GetCart(phoneNumber);
            }
        }

        private string? GetUserPhoneNumber()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return User.FindFirst("PhoneNumber")?.Value;
            }
            return null;
        }

        private async Task LoadDeliverySettingsAsync()
        {
            try
            {
                DeliveryNotice = await _deliveryService.GetDeliveryNoticeAsync();
                ContactForDelivery = await _deliveryService.GetContactForDeliveryAsync();
                IsDeliveryEnabled = await _deliveryService.IsDeliveryEnabledAsync();
                MinOrderForFreeDelivery = await _deliveryService.GetMinOrderForFreeDeliveryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في جلب إعدادات التوصيل");
                // استخدام القيم الافتراضية
                DeliveryNotice = "رسوم التوصيل تختلف حسب المنطقة والكمية. سيتم تحديد الرسوم عند تأكيد الطلب.";
                ContactForDelivery = "للاستفسار عن رسوم التوصيل، يرجى التواصل معنا.";
                IsDeliveryEnabled = true;
                MinOrderForFreeDelivery = 1000m;
            }
        }
    }
}