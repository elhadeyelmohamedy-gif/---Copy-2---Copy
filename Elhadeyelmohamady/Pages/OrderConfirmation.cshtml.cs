using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Models;
using BasetWeb.Services;

namespace BasetWeb.Pages
{
    public class OrderConfirmationModel : PageModel
    {
        private readonly JsonBinService _jsonBinService;
        private readonly ILogger<OrderConfirmationModel> _logger;

        public CustomerOrder? Order { get; set; }
        public List<CustomerOrder> Orders { get; set; } = new();

        public OrderConfirmationModel(ILogger<OrderConfirmationModel> logger)
        {
            _logger = logger;
            _jsonBinService = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task<IActionResult> OnGetAsync(int? orderId, string? orderIds)
        {
            try
            {
                var store = await _jsonBinService.GetAsync();

                // =============================
                // Multiple orders
                // =============================
                if (!string.IsNullOrEmpty(orderIds))
                {
                    var ids = orderIds.Split(',').Select(int.Parse).ToList();

                    Orders = store.Orders
                        .Where(o => ids.Contains(o.Id))
                        .ToList();

                    if (!Orders.Any())
                        return RedirectToPage("/Catalog");

                    return Page();
                }

                // =============================
                // Single order
                // =============================
                if (orderId == null)
                    return RedirectToPage("/Catalog");

                Order = store.Orders.FirstOrDefault(o => o.Id == orderId.Value);

                if (Order == null)
                    return RedirectToPage("/Catalog");

                Orders.Add(Order);

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading order confirmation");
                return RedirectToPage("/Catalog");
            }
        }
    }
}
