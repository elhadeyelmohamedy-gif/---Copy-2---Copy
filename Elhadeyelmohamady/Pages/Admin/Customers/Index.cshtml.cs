
using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Admin.Customers;

public class IndexModel : PageModel
{
    private readonly JsonBinService _bin = new("69442a0f43b1c97be9f767d4");
    public List<Customer> Customers { get; set; } = new();

    public async Task OnGetAsync()
    {
        var store = await _bin.GetAsync();
        Customers = store.Customers;
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var store = await _bin.GetAsync();
        store.Customers.RemoveAll(c => c.Id == id);
        await _bin.SaveAsync(store);
        return RedirectToPage();
    }
}
