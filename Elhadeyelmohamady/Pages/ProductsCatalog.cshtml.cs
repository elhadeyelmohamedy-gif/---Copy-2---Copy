using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages
{
    public class ProductsCatalogModel : PageModel
    {
        public IActionResult OnGet()
        {
            return RedirectToPage("/Catalog");
        }
    }
}
