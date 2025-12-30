using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Customers
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly JsonBinService _json;

        [BindProperty]
        public Customer Customer { get; set; } = new();

        public EditModel()
        {
            _json = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var store = await _json.GetAsync();
            var customer = store.Customers.FirstOrDefault(c => c.Id == id);

            if (customer == null)
                return RedirectToPage("Index");

            Customer = customer;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var store = await _json.GetAsync();
            var existing = store.Customers.FirstOrDefault(c => c.Id == Customer.Id);

            if (existing != null)
            {
                existing.Name = Customer.Name;
                existing.PhoneNumber = Customer.PhoneNumber;
                existing.Email = Customer.Email;
                existing.Address = Customer.Address;
                existing.City = Customer.City;
            }

            await _json.SaveAsync(store);
            return RedirectToPage("Index");
        }
    }
}
