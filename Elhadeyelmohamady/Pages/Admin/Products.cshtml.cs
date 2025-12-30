using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Admin
{
    public class ProductsModel : PageModel
    {
        private readonly ProductService _productService;
        private readonly SqlDatabaseService _sqlDatabaseService;
        private readonly ILogger<ProductsModel> _logger;

        public List<Product> Products { get; set; } = new List<Product>();
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        public ProductsModel(ProductService productService, SqlDatabaseService sqlDatabaseService, ILogger<ProductsModel> logger)
        {
            _productService = productService;
            _sqlDatabaseService = sqlDatabaseService;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            await LoadProductsAsync();
        }

        public async Task<IActionResult> OnPostToggleAvailabilityAsync(int id)
        {
            try
            {
                _logger.LogInformation("محاولة تغيير حالة المنتج {ProductId}", id);
                
                // جلب المنتج من قاعدة البيانات
                var product = await _sqlDatabaseService.GetProductByIdAsync(id);
                if (product == null)
                {
                    ErrorMessage = "المنتج غير موجود";
                    await LoadProductsAsync();
                    return Page();
                }

                // تبديل حالة التفعيل
                product.IsActive = !product.IsActive;
                
                // تحديث المنتج في قاعدة البيانات
                await _sqlDatabaseService.UpdateProductInDatabaseAsync(product);
                
                string status = product.IsActive ? "تم تفعيل" : "تم تعطيل";
                SuccessMessage = $"{status} المنتج \"{product.Name}\" بنجاح";
                _logger.LogInformation("تم تغيير حالة المنتج {ProductId} إلى {IsActive}", id, product.IsActive);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تغيير حالة المنتج {ProductId}", id);
                ErrorMessage = $"حدث خطأ أثناء تغيير حالة المنتج: {ex.Message}";
            }

            await LoadProductsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("محاولة حذف المنتج {ProductId}", id);
                
                // جلب المنتج من قاعدة البيانات أولاً للحصول على اسمه
                var product = await _sqlDatabaseService.GetProductByIdAsync(id);
                if (product == null)
                {
                    ErrorMessage = "المنتج غير موجود";
                    await LoadProductsAsync();
                    return Page();
                }

                string productName = product.Name;
                
                // حذف الصورة إذا كانت موجودة
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    _productService.DeleteProduct(id); // لحذف الصورة فقط
                }
                
                // حذف المنتج من قاعدة البيانات
                await _sqlDatabaseService.DeleteProductAsync(id);
                
                SuccessMessage = $"تم حذف المنتج \"{productName}\" بنجاح";
                _logger.LogInformation("تم حذف المنتج {ProductId} - {ProductName}", id, productName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في حذف المنتج {ProductId}", id);
                ErrorMessage = $"حدث خطأ أثناء حذف المنتج: {ex.Message}";
            }

            await LoadProductsAsync();
            return Page();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _logger.LogInformation("جلب جميع المنتجات من قاعدة البيانات...");
                Products = await _sqlDatabaseService.GetAllProductsAsync();
                
                if (Products == null || !Products.Any())
                {
                    _logger.LogWarning("لا توجد منتجات في قاعدة البيانات");
                    Products = new List<Product>();
                }
                else
                {
                    _logger.LogInformation("تم جلب {Count} منتج من قاعدة البيانات", Products.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في جلب المنتجات من قاعدة البيانات");
                Products = new List<Product>();
                ErrorMessage = "حدث خطأ أثناء جلب المنتجات من قاعدة البيانات";
            }
        }
    }
}