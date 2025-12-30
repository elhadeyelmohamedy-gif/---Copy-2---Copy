using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Customers
{
    [Authorize(Roles = "Admin")]
    public class DetailsModel : PageModel
    {
        private readonly JsonBinService _json;

        public Customer? Customer { get; set; }
        public List<CustomerOrder> Orders { get; set; } = new();

        public DetailsModel()
        {
            // نفس BIN اللي فيه Customers + Orders
            _json = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var store = await _json.GetAsync();

            // جلب العميل
            Customer = store.Customers.FirstOrDefault(c => c.Id == id);
            if (Customer == null)
                return RedirectToPage("Index");

            // جلب طلبات العميل عن طريق رقم التليفون
            Orders = store.Orders
                .Where(o => o.PhoneNumber == Customer.PhoneNumber)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return Page();
        }
    }
}
