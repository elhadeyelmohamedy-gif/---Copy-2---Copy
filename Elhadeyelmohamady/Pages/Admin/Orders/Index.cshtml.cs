using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Admin.Orders
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly JsonBinService _json;

        public List<CustomerOrder> Orders { get; set; } = new();

        public IndexModel()
        {
            // نفس BIN اللي فيه orders و customers
            _json = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task OnGetAsync(string? status, string? customerName, string? phone)
        {
            var store = await _json.GetAsync();

            Orders = store.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            if (!string.IsNullOrWhiteSpace(status))
            {
                Orders = Orders
                    .Where(o => o.Status == status)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(customerName))
            {
                Orders = Orders
                    .Where(o => o.CustomerName.Contains(customerName,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(phone))
            {
                Orders = Orders
                    .Where(o => o.PhoneNumber.Contains(phone))
                    .ToList();
            }
        }

        // ✅ حذف الطلب
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var store = await _json.GetAsync();
            var order = store.Orders.FirstOrDefault(o => o.Id == id);

            if (order != null)
            {
                store.Orders.Remove(order);
                await _json.SaveAsync(store);
            }

            return RedirectToPage();
        }
    }
}
