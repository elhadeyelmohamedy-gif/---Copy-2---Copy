using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Services;
using BasetWeb.Models;

namespace BasetWeb.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly ProductService _productService;
    private readonly SqlDatabaseService _sqlDatabaseService;

    public List<Product> FeaturedProducts { get; set; } = new();
    public List<Product> NewProducts { get; set; } = new();
    public List<Product> PopularProducts { get; set; } = new();
    public List<CategoryInfo> Categories { get; set; } = new();
    
    public class CategoryInfo
    {
        public string Name { get; set; } = string.Empty;
        public int ProductCount { get; set; }
        public bool IsAvailable { get; set; }
    }

    public IndexModel(ILogger<IndexModel> logger, ProductService productService, SqlDatabaseService sqlDatabaseService)
    {
        _logger = logger;
        _productService = productService;
        _sqlDatabaseService = sqlDatabaseService;
    }

    public async Task OnGetAsync()
    {
        await LoadDataAsync();
    }

    public async Task<IActionResult> OnPostAddToCartAsync(int productId, int quantity = 1)
    {
        // التحقق من تسجيل دخول المستخدم
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToPage("/PhoneLogin", new { returnUrl = "/" });
        }

        // إعادة توجيه إلى صفحة Catalog مع معالج AddToCart
        return RedirectToPage("/Catalog", "AddToCart", new { productId, quantity });
    }

    private async Task LoadDataAsync()
    {
        try
        {
            _logger.LogInformation("جلب المنتجات من قاعدة البيانات...");
            
            // جلب المنتجات من قاعدة البيانات
            var allProducts = await _sqlDatabaseService.GetAllProductsAsync();
            
            if (allProducts == null || !allProducts.Any())
            {
                _logger.LogWarning("لا توجد منتجات في قاعدة البيانات");
                FeaturedProducts = new List<Product>();
                NewProducts = new List<Product>();
                PopularProducts = new List<Product>();
                Categories = new List<CategoryInfo>();
                return;
            }
            
            _logger.LogInformation("تم جلب {Count} منتج من قاعدة البيانات", allProducts.Count);
            
            // المنتجات المميزة (أول 6 منتجات متاحة)
            FeaturedProducts = allProducts.Where(p => p.IsActive && p.AvailableQuantity > 0).Take(6).ToList();
            
            // المنتجات الجديدة (آخر 4 منتجات متاحة)
            NewProducts = allProducts.Where(p => p.IsActive && p.AvailableQuantity > 0).TakeLast(4).ToList();
            
            // المنتجات الشائعة (منتجات عشوائية متاحة)
            PopularProducts = allProducts.Where(p => p.IsActive && p.AvailableQuantity > 0).OrderBy(x => Guid.NewGuid()).Take(4).ToList();
            
            // الفئات مع معلومات التوفر
            Categories = allProducts
                .Where(p => !string.IsNullOrEmpty(p.Category))
                .GroupBy(p => p.Category)
                .Select(g => new CategoryInfo
                {
                    Name = g.Key ?? "",
                    ProductCount = g.Count(),
                    IsAvailable = g.Any(p => p.IsActive && p.AvailableQuantity > 0)
                })
                .OrderBy(c => c.Name)
                .ToList();
                
            _logger.LogInformation("المنتجات المميزة: {Count}, الجديدة: {NewCount}, الشائعة: {PopularCount}, الفئات: {CategoriesCount}", 
                FeaturedProducts.Count, NewProducts.Count, PopularProducts.Count, Categories.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "خطأ في جلب المنتجات من قاعدة البيانات");
            FeaturedProducts = new List<Product>();
            NewProducts = new List<Product>();
            PopularProducts = new List<Product>();
            Categories = new List<CategoryInfo>();
        }
    }
}
