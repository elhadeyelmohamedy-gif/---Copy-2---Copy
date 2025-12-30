using BasetWeb.Models;
using BasetWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BasetWeb.Pages.Admin.Products
{
    public class AddModel : PageModel
    {
        private readonly ProductService _productService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        [BindProperty]
        public Product Product { get; set; } = new Product();

        [BindProperty]
        [Display(Name = "فئة جديدة")]
        public string? NewCategory { get; set; } = string.Empty;

        public List<string> Categories { get; set; } = new List<string>();
        public string ErrorMessage { get; set; } = string.Empty;
        public string InfoMessage { get; set; } = string.Empty;

        public AddModel(ProductService productService, IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _webHostEnvironment = webHostEnvironment;
        }

        public void OnGet()
        {
            try
            {
                Categories = _productService.GetCategories();
                Product = new Product();

                if (!Categories.Any())
                {
                    InfoMessage = "لا توجد فئات متاحة. يمكنك إضافة فئة جديدة أثناء إضافة المنتج.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "حدث خطأ أثناء تحميل الفئات";
                Console.WriteLine($"خطأ في تحميل الفئات: {ex.Message}");
            }
        }

        public IActionResult OnPost(IFormFile ProductImage)
        {
            try
            {
                // طباعة البيانات المستلمة للتشخيص
                Console.WriteLine($"Product Name: {Product?.Name}");
                Console.WriteLine($"Product Price: {Product?.Price}");
                Console.WriteLine($"Product Category: {Product?.Category}");
                Console.WriteLine($"New Category: {NewCategory}");

                // التحقق من صحة البيانات الأساسية
                if (string.IsNullOrWhiteSpace(Product?.Name))
                {
                    ModelState.AddModelError("Product.Name", "اسم المنتج مطلوب");
                }

                if (Product?.Price <= 0)
                {
                    ModelState.AddModelError("Product.Price", "السعر يجب أن يكون أكبر من صفر");
                }

                if (string.IsNullOrWhiteSpace(Product?.Category))
                {
                    ModelState.AddModelError("Product.Category", "الفئة مطلوبة");
                }

                // إذا تم اختيار "أخرى" كفئة، التحقق من الفئة الجديدة
                if (Product?.Category == "أخرى" && string.IsNullOrWhiteSpace(NewCategory))
                {
                    ModelState.AddModelError("NewCategory", "يجب إدخال اسم الفئة الجديدة");
                }

                // إزالة خطأ NewCategory إذا لم يتم اختيار "أخرى"
                if (Product?.Category != "أخرى")
                {
                    ModelState.Remove("NewCategory");
                }

                // طباعة أخطاء ModelState
                if (!ModelState.IsValid)
                {
                    foreach (var error in ModelState)
                    {
                        Console.WriteLine($"ModelState Error - Key: {error.Key}, Errors: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                    }
                    Categories = _productService.GetCategories();
                    return Page();
                }

                // إذا تم اختيار "أخرى" كفئة، استخدم الفئة الجديدة
                if (Product.Category == "أخرى" && !string.IsNullOrEmpty(NewCategory))
                {
                    Product.Category = NewCategory.Trim();
                }

                // التأكد من أن الكمية ليست سالبة
                if (Product.AvailableQuantity < 0)
                {
                    Product.AvailableQuantity = 0;
                }

                // توليد رمز المنتج تلقائicação إذا لم يتم إدخاله
                if (string.IsNullOrWhiteSpace(Product.SKU))
                {
                    Product.SKU = GenerateProductSKU(Product.Name, Product.Category);
                }

                Console.WriteLine($"Adding product: {Product.Name} with SKU: {Product.SKU}");

                // إضافة المنتج
                var addedProduct = _productService.AddProduct(Product, ProductImage);

                Console.WriteLine($"Product added successfully with ID: {addedProduct.Id}");

                // إعادة التوجيه إلى صفحة قائمة المنتجات مع رسالة نجاح
                TempData["SuccessMessage"] = $"تم إضافة المنتج \"{addedProduct.Name}\" بنجاح";
                return RedirectToPage("/Admin/Products");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in OnPost: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                ErrorMessage = $"حدث خطأ أثناء إضافة المنتج: {ex.Message}";
                Categories = _productService.GetCategories();
                return Page();
            }
        }

        private string GenerateProductSKU(string productName, string category)
        {
            // إنشاء رمز المنتج من أول 3 أحرف من الاسم و أول 3 أحرف من الفئة
            var namePrefix = productName?.Length >= 3 ? productName.Substring(0, 3).ToUpper() : productName?.ToUpper() ?? "PRD";
            var categoryPrefix = category?.Length >= 3 ? category.Substring(0, 3).ToUpper() : category?.ToUpper() ?? "CAT";
            var randomNumber = new Random().Next(100, 999);
            
            return $"{namePrefix}-{categoryPrefix}-{randomNumber}";
        }
    }
}
