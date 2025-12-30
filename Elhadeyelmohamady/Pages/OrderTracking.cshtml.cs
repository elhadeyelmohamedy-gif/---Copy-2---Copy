using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages
{
    [Authorize]
    public class OrderTrackingModel : PageModel
    {
        private readonly JsonBinService _json;

        public List<CustomerOrder> Orders { get; set; } = new();

        public OrderTrackingModel()
        {
            // نفس BIN المستخدم في كل المشروع
            _json = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task OnGetAsync()
        {
            var phone = User.FindFirst("PhoneNumber")?.Value;
            if (string.IsNullOrEmpty(phone))
                return;

            var store = await _json.GetAsync();

            Orders = store.Orders
                .Where(o =>
                    o.PhoneNumber == phone &&
                    o.OrderDate >= DateTime.Now.AddDays(-30))
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }
    }
}
