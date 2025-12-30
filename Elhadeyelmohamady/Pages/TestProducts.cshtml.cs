using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BasetWeb.Models;
using BasetWeb.Services;

namespace BasetWeb.Pages
{
    public class TestProductsModel : PageModel
    {
        private readonly SqlDatabaseService _sqlDatabaseService;
        private readonly ILogger<TestProductsModel> _logger;

        public List<Product> Products { get; set; } = new List<Product>();
        public string ErrorMessage { get; set; } = string.Empty;

        public TestProductsModel(SqlDatabaseService sqlDatabaseService, ILogger<TestProductsModel> logger)
        {
            _sqlDatabaseService = sqlDatabaseService;
            _logger = logger;
        }

        public void OnGet()
        {
        }

        public async Task OnPostAsync()
        {
            try
            {
                _logger.LogInformation("=== بدء اختبار جلب المنتجات ===");
                
                Products = await _sqlDatabaseService.GetAllProductsAsync();
                
                _logger.LogInformation("تم جلب {Count} منتج من قاعدة البيانات", Products?.Count ?? 0);
                
                if (Products != null && Products.Count > 0)
                {
                    foreach (var product in Products)
                    {
                        _logger.LogInformation("منتج: ID={Id}, Name={Name}, Price={Price}, Quantity={Quantity}, Active={IsActive}", 
                            product.Id, product.Name, product.Price, product.AvailableQuantity, product.IsActive);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في جلب المنتجات");
                ErrorMessage = ex.Message;
            }
        }
    }
}