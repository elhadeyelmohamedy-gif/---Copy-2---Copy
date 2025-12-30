using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Admin.Orders
{
    [Authorize(Roles = "Admin")]
    public class DetailsModel : PageModel
    {
        private readonly JsonBinService _json;

        public CustomerOrder? Order { get; set; }

        // ✅ علشان الـ View
        public string? ErrorMessage { get; set; }

        public DetailsModel()
        {
            _json = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var store = await _json.GetAsync();

            Order = store.Orders.FirstOrDefault(o => o.Id == id);

            if (Order == null)
            {
                ErrorMessage = "الطلب غير موجود";
                return Page();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostChangeStatusAsync(int id, string status)
        {
            var store = await _json.GetAsync();
            var order = store.Orders.FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                ErrorMessage = "الطلب غير موجود";
                return Page();
            }

            order.Status = status;
            await _json.SaveAsync(store);

            return RedirectToPage("./Details", new { id });
        }
    }
}
