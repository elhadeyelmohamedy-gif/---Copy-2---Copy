using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Admin.Orders
{
    [Authorize(Roles = "Admin")]
    public class PrintModel : PageModel
    {
        private readonly JsonBinService _json;

        public CustomerOrder? Order { get; set; }

        public PrintModel()
        {
            _json = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var store = await _json.GetAsync();
            Order = store.Orders.FirstOrDefault(o => o.Id == id);

            if (Order == null)
                return RedirectToPage("./Index");

            return Page();
        }
    }
}
