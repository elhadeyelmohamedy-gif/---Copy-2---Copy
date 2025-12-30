using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Admin
{
    public class CustomersModel : PageModel
    {
        private readonly JsonBinService _jsonBinService;

        public List<Customer> Customers { get; set; } = new();

        public CustomersModel()
        {
            _jsonBinService = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task OnGetAsync()
        {
            var store = await _jsonBinService.GetAsync();
            Customers = store.Customers;
        }
    }
}
