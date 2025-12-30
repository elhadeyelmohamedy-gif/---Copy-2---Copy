using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Models;
using BasetWeb.Services;

namespace BasetWeb.Pages
{
    public class OrderModel : PageModel
    {
        private readonly ProductService _productService;
        private readonly SqlDatabaseService _sqlDbService;
        private readonly ILogger<OrderModel> _logger;

        [BindProperty]
        public CustomerOrder Order { get; set; } = new CustomerOrder();

        public Product? SelectedProduct { get; set; }
        public List<CustomerOrder> PreviousOrders { get; set; } = new();
        public bool HasPreviousOrders => PreviousOrders.Any();

        [TempData] public string? SuccessMessage { get; set; }
        [TempData] public string? ErrorMessage { get; set; }

        public OrderModel(
            ProductService productService,
            SqlDatabaseService sqlDbService,
            ILogger<OrderModel> logger)
        {
            _productService = productService;
            _sqlDbService = sqlDbService;
            _logger = logger;
        }

        // =======================
        // GET
        // =======================
        public async Task<IActionResult> OnGetAsync(int id, string? phoneNumber)
        {
            SelectedProduct = _productService.GetProductById(id);
            if (SelectedProduct == null)
                return RedirectToPage("/Catalog");

            Order.ProductId = SelectedProduct.Id;

            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                var customer = await _sqlDbService.GetCustomerByPhoneAsync(phoneNumber);
                if (customer != null)
                {
                    Order.CustomerName = customer.Name;
                    Order.PhoneNumber = customer.PhoneNumber;
                    Order.Email = customer.Email;
                    Order.Address = customer.Address;

                    PreviousOrders =
                        await _sqlDbService.GetOrdersByPhoneNumberAsync(phoneNumber);
                }
            }

            return Page();
        }

        // =======================
        // POST (CREATE ORDER)
        // =======================
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                SelectedProduct = _productService.GetProductById(Order.ProductId);
                return Page();
            }

            try
            {
                SelectedProduct = _productService.GetProductById(Order.ProductId);
                if (SelectedProduct == null)
                    throw new Exception("المنتج غير موجود");

                // ✅ حساب إجمالي السعر
                Order.TotalPrice = Order.Quantity * SelectedProduct.Price;

                // ✅ إنشاء الطلب
                int orderId = await _sqlDbService.CreateOrderAsync(
                    Order.PhoneNumber,
                    Order.TotalPrice,
                    "جديد"
                );

                // ✅ إضافة عنصر الطلب
                await _sqlDbService.AddOrderItemAsync(
                    orderId,
                    SelectedProduct.Id,
                    SelectedProduct.Name,
                    Order.Quantity,
                    SelectedProduct.Price
                );

                return RedirectToPage("/OrderConfirmation", new { id = orderId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Order creation failed");
                ErrorMessage = "حدث خطأ أثناء إنشاء الطلب";
                SelectedProduct = _productService.GetProductById(Order.ProductId);
                return Page();
            }
        }

        // =======================
        // CHECK PHONE
        // =======================
        public IActionResult OnPostCheckPhone()
        {
            if (string.IsNullOrWhiteSpace(Order.PhoneNumber))
            {
                ErrorMessage = "يرجى إدخال رقم الهاتف";
                return RedirectToPage("/Order", new { id = Order.ProductId });
            }

            return RedirectToPage(
                "/Order",
                new { id = Order.ProductId, phoneNumber = Order.PhoneNumber }
            );
        }
    }
}
