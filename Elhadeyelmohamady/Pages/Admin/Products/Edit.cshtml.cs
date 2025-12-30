using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BasetWeb.Pages.Admin.Products
{
    public class EditModel : PageModel
    {
        private readonly ProductService _productService;
        private readonly SqlDatabaseService _sqlDatabaseService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<EditModel> _logger;

        [BindProperty]
        public Product? Product { get; set; }

        public List<string> Categories { get; set; } = new List<string>();
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public EditModel(ProductService productService, SqlDatabaseService sqlDatabaseService, IWebHostEnvironment webHostEnvironment, ILogger<EditModel> logger)
        {
            _productService = productService;
            _sqlDatabaseService = sqlDatabaseService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                _logger.LogInformation("محاولة جلب المنتج بالمعرف: {ProductId}", id);
                
                Product = await _sqlDatabaseService.GetProductByIdAsync(id);
                if (Product == null)
                {
                    _logger.LogWarning("لم يتم العثور على المنتج بالمعرف: {ProductId}", id);
                    TempData["ErrorMessage"] = "المنتج غير موجود";
                    return RedirectToPage("/Admin/Products");
                }

                _logger.LogInformation("تم العثور على المنتج: {ProductName}", Product.Name);
                Categories = _productService.GetCategories();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في جلب المنتج بالمعرف: {ProductId}", id);
                ErrorMessage = "حدث خطأ أثناء جلب بيانات المنتج";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync(IFormFile? ProductImage, string? newCategory)
        {
            if (Product == null || Product.Id <= 0)
            {
                _logger.LogWarning("محاولة تحديث منتج فارغ أو بمعرف غير صحيح. ProductId: {ProductId}", Product?.Id ?? 0);
                ErrorMessage = "معرف المنتج غير صحيح";
                Categories = _productService.GetCategories();
                return Page();
            }

            // التحقق من وجود المنتج في قاعدة البيانات أولاً
            var existingProduct = await _sqlDatabaseService.GetProductByIdAsync(Product.Id);
            if (existingProduct == null)
            {
                _logger.LogWarning("المنتج غير موجود في قاعدة البيانات. ProductId: {ProductId}", Product.Id);
                ErrorMessage = "المنتج غير موجود في قاعدة البيانات";
                Categories = _productService.GetCategories();
                return Page();
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("بيانات المنتج غير صحيحة");
                Categories = _productService.GetCategories();
                return Page();
            }

            try
            {
                _logger.LogInformation("محاولة تحديث المنتج: {ProductId} - {ProductName}", Product.Id, Product.Name);

                // نسخ البيانات الجديدة إلى المنتج الموجود
                existingProduct.Name = Product.Name;
                existingProduct.SKU = Product.SKU;
                existingProduct.Description = Product.Description;
                existingProduct.Price = Product.Price;
                existingProduct.AvailableQuantity = Product.AvailableQuantity;
                existingProduct.Category = Product.Category;

                // إذا تم اختيار "أخرى" كفئة، استخدم الفئة الجديدة
                if (existingProduct.Category == "أخرى" && !string.IsNullOrEmpty(newCategory))
                {
                    existingProduct.Category = newCategory;
                    _logger.LogInformation("تم تحديث فئة المنتج إلى: {Category}", newCategory);
                }

                // تحديث المنتج باستخدام ProductService (يحتوي على معالجة الصور)
                var updatedProduct = _productService.UpdateProduct(existingProduct, ProductImage);

                // تحديث المنتج في قاعدة البيانات أيضاً
                await _sqlDatabaseService.UpdateProductInDatabaseAsync(updatedProduct);

                _logger.LogInformation("تم تحديث المنتج بنجاح: {ProductName}", updatedProduct.Name);
                TempData["SuccessMessage"] = $"تم تحديث المنتج \"{updatedProduct.Name}\" بنجاح";
                return RedirectToPage("/Admin/Products");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تحديث المنتج: {ProductId}", Product.Id);
                ErrorMessage = $"حدث خطأ أثناء تحديث المنتج: {ex.Message}";
                Categories = _productService.GetCategories();
                return Page();
            }
        }
    }
}