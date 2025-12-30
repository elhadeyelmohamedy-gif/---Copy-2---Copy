using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Customers
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly JsonBinService _json;

        public List<Customer> Customers { get; set; } = new();

        public IndexModel()
        {
            _json = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task OnGetAsync()
        {
            var store = await _json.GetAsync();
            Customers = store.Customers;
        }
    }
}
