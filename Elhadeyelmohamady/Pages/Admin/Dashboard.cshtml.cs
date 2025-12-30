using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Models;
using BasetWeb.Services;

namespace BasetWeb.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class DashboardModel : PageModel
    {
        private readonly JsonBinService _jsonBinService;

        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
        public decimal TotalSales { get; set; }
        public List<CustomerOrder> RecentOrders { get; set; } = new();

        public DashboardModel()
        {
            _jsonBinService = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task OnGetAsync()
        {
            var store = await _jsonBinService.GetAsync();

            TotalOrders = store.Orders.Count;
            TotalCustomers = store.Customers.Count;
            TotalSales = store.Orders.Sum(o => o.TotalPrice);

            RecentOrders = store.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToList();

            // المنتجات لسه من Sheety / SQL
            TotalProducts = 0;
        }
    }
}
