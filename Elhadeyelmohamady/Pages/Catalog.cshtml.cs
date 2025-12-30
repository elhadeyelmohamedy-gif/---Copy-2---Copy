using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class CatalogModel : PageModel
{
    private readonly ProductService _productService;

    public List<Product> Products { get; set; } = new();
    public List<string> Categories { get; set; } = new();

    // ===== Filters =====
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public decimal? MinPrice { get; set; }

    [BindProperty(SupportsGet = true)]
    public decimal? MaxPrice { get; set; }

    // ⚠️ بنستقبلها string ونحوّلها List بنفسنا
    [BindProperty(SupportsGet = true)]
    public string? CategoriesFilter { get; set; }

    public List<string> SelectedCategories { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Sort { get; set; }

    public decimal MaxPriceInDb { get; set; }

    public CatalogModel(ProductService productService)
    {
        _productService = productService;

    }
    public void OnGet()
    {
        var products = _productService.GetAllProducts();

        // =========================
        // Categories list (UI)
        // =========================
        Categories = products
            .Where(p => !string.IsNullOrWhiteSpace(p.Category))
            .Select(p => p.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        // =========================
        // Max price for slider
        // =========================
        MaxPriceInDb = products.Any() ? products.Max(p => p.Price) : 0;

        // =========================
        // Parse selected categories
        // =========================
        if (!string.IsNullOrWhiteSpace(CategoriesFilter))
        {
            SelectedCategories = CategoriesFilter
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .ToList();
        }

        // =========================
        // 🔍 Search (ONLY if filled)
        // =========================
        if (!string.IsNullOrWhiteSpace(Search))
        {
            products = products
                .Where(p =>
                    p.Name.Contains(Search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // =========================
        // 💰 Price filter (auto)
        // =========================
        if (MinPrice.HasValue)
            products = products.Where(p => p.Price >= MinPrice.Value).ToList();

        if (MaxPrice.HasValue)
            products = products.Where(p => p.Price <= MaxPrice.Value).ToList();

        // =========================
        // 🏷️ Category filter (multi)
        // =========================
        if (SelectedCategories.Any())
        {
            products = products
                .Where(p =>
                    !string.IsNullOrEmpty(p.Category) &&
                    SelectedCategories.Contains(p.Category))
                .ToList();
        }

        // =========================
        // ↕️ Sorting
        // =========================
        products = Sort switch
        {
            "price_asc"  => products.OrderBy(p => p.Price).ToList(),
            "price_desc" => products.OrderByDescending(p => p.Price).ToList(),
            "name_asc"   => products.OrderBy(p => p.Name).ToList(),
            "name_desc"  => products.OrderByDescending(p => p.Name).ToList(),
            _ => products
        };

        Products = products;
    }
}
