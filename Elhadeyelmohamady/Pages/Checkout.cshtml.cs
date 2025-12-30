using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Models;
using BasetWeb.Services;

namespace BasetWeb.Pages
{
    [Authorize]
    public class CheckoutModel : PageModel
    {
        private readonly CartService _cartService;
        private readonly ILogger<CheckoutModel> _logger;
        private readonly JsonBinService _jsonBinService;

        [BindProperty]
        public CustomerOrder Order { get; set; } = new CustomerOrder();

        public Cart Cart { get; set; } = new Cart();
        public string ErrorMessage { get; set; } = string.Empty;

        public CheckoutModel(
            CartService cartService,
            ILogger<CheckoutModel> logger)
        {
            _cartService = cartService;
            _logger = logger;

            // ⚠️ نفس BIN المستخدم في كل المشروع
            _jsonBinService = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        // ======================
        // GET
        // ======================
        public async Task<IActionResult> OnGet()
        {
            var phoneNumber = GetUserPhoneNumber();
            if (string.IsNullOrEmpty(phoneNumber))
                return RedirectToPage("/PhoneLogin");

            Cart = _cartService.GetCart(phoneNumber);
            if (!Cart.Items.Any())
                return RedirectToPage("/Cart");

            Order.PhoneNumber = phoneNumber;
            Order.CustomerName = User.FindFirst("FullName")?.Value ?? "";

            try
            {
                var store = await _jsonBinService.GetAsync();
                var customer = store.Customers
                    .FirstOrDefault(c => c.PhoneNumber == phoneNumber);

                if (customer != null)
                {
                    Order.Email = customer.Email ?? "";
                    Order.Address = customer.Address ?? "";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تحميل بيانات العميل");
            }

            return Page();
        }

        // ======================
        // POST
        // ======================
        public async Task<IActionResult> OnPost()
        {
            var phoneNumber = GetUserPhoneNumber();
            if (string.IsNullOrEmpty(phoneNumber))
                return RedirectToPage("/PhoneLogin");

            Cart = _cartService.GetCart(phoneNumber);
            if (!Cart.Items.Any())
            {
                ErrorMessage = "السلة فارغة. لا يمكن إتمام الطلب.";
                return Page();
            }

            try
            {
                var store = await _jsonBinService.GetAsync();

                // ======================
                // حساب إجمالي الطلب
                // ======================
                decimal totalAmount =
                    Cart.Items.Sum(i => i.Price * i.Quantity);

                // ======================
                // ADD / UPDATE CUSTOMER (✔ إصلاح Id هنا)
                // ======================
                var existingCustomer = store.Customers
                    .FirstOrDefault(c => c.PhoneNumber == phoneNumber);

                if (existingCustomer == null)
                {
                    int newCustomerId = store.Customers.Any()
                        ? store.Customers.Max(c => c.Id) + 1
                        : 1;

                    store.Customers.Add(new Customer
                    {
                        Id = newCustomerId,
                        CustomerName = Order.CustomerName,
                        PhoneNumber = phoneNumber,
                        Email = Order.Email,
                        Address = Order.Address
                    });
                }
                else
                {
                    existingCustomer.CustomerName = Order.CustomerName;
                    existingCustomer.Email = Order.Email;
                    existingCustomer.Address = Order.Address;
                }

                // ======================
                // CREATE ORDER
                // ======================
                Order.Id = store.Orders.Any()
                    ? store.Orders.Max(o => o.Id) + 1
                    : 1;

                Order.TotalPrice = totalAmount;
                Order.Status = "جديد";
                Order.OrderDate = DateTime.Now;

                store.Orders.Add(Order);

                // ======================
                // SAVE
                // ======================
                await _jsonBinService.SaveAsync(store);

                // تفريغ السلة
                _cartService.ClearCart(phoneNumber);

                return RedirectToPage("/OrderConfirmation",
                    new { orderId = Order.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء الطلب");
                ErrorMessage = "حدث خطأ أثناء إنشاء الطلب.";
                return Page();
            }
        }

        // ======================
        // Helpers
        // ======================
        private string? GetUserPhoneNumber()
        {
            return User.Identity?.IsAuthenticated == true
                ? User.FindFirst("PhoneNumber")?.Value
                : null;
        }
    }
}
