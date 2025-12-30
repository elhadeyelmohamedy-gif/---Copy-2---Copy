using BasetWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Customers
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly JsonBinService _json;

        public DeleteModel()
        {
            _json = new JsonBinService("69442a0f43b1c97be9f767d4");
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var store = await _json.GetAsync();
            var c = store.Customers.FirstOrDefault(x => x.Id == id);
            if (c != null)
            {
                store.Customers.Remove(c);
                await _json.SaveAsync(store);
            }
            return RedirectToPage("Index");
        }
    }
}
