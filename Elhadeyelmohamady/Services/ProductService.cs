using BasetWeb.Models;
using Newtonsoft.Json.Linq;

namespace BasetWeb.Services
{
    public class ProductService
    {
        // ⚠️ تأكد إن الرابط ده شغال لما تفتحه في المتصفح
        private const string SHEETY_URL =
            "https://api.sheety.co/e0710ea994f40852356fe2c9b8ba0b46/%D8%A7%D8%B5%D9%86%D8%A7%D9%81%20%D8%A7%D9%84%D9%87%D8%AF%D9%89/sheet2";

        private readonly SqlDatabaseService _db;

        public ProductService(SqlDatabaseService db)
        {
            _db = db;
        }

        // ================= PRODUCTS (FROM SHEETY) =================

        public List<Product> GetAllProducts()
        {
            try
            {
                using var client = new HttpClient();
                var json = client.GetStringAsync(SHEETY_URL).Result;

                var root = JObject.Parse(json);

                // اسم الجدول = sheet2
                var items = root["sheet2"] as JArray;

                var list = new List<Product>();
                if (items == null) return list;

                foreach (var x in items)
                {
                    list.Add(new Product
                    {
                        Id = x.Value<int?>("id") ?? 0,

                        Name = x.Value<string>("إسم الصنف") ?? "",

                        Category = x.Value<string>("فئه الصنف") ?? "",

                        Price = x.Value<decimal?>("سعر البيع") ?? 0,

                        AvailableQuantity = x.Value<int?>("stock") ?? 0,

                        // ✅ الشركة / المورد (لو العمود موجود)
                        Company = x.Value<string>("المورد") ?? "",

                        IsActive = true
                    });
                }

                return list;
            }
            catch
            {
                return new List<Product>();
            }
        }

        public Product? GetProductById(int id)
            => GetAllProducts().FirstOrDefault(p => p.Id == id);

        public List<Product> GetAvailableProducts()
            => GetAllProducts()
                .Where(p => p.AvailableQuantity > 0)
                .ToList();

        public List<Product> GetProductsByCategory(string category)
            => GetAllProducts()
                .Where(p => p.Category == category)
                .ToList();

        public List<string> GetCategories()
            => GetAllProducts()
                .Select(p => p.Category ?? "")
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .ToList();

        // ================= CRUD (ADMIN – SAFE STUBS) =================

        public Product AddProduct(Product product, IFormFile file = null!)
            => product;

        public Product UpdateProduct(Product product, IFormFile file = null!)
            => product;

        public void DeleteProduct(int id) { }

        // ================= ORDERS (PASS THROUGH SQL) =================

        public List<CustomerOrder> GetAllOrders()
            => _db.GetAllOrdersAsync().Result;

        public List<CustomerOrder> GetOrdersByStatus(string status)
            => _db.GetOrdersByStatusAsync(status).Result;

        public CustomerOrder? GetOrderById(int id)
            => _db.GetOrderByIdAsync(id).Result;

        public CustomerOrder UpdateOrderStatus(int id, string status)
        {
            _db.UpdateOrderStatusAsync(id, status).Wait();
            return GetOrderById(id)!;
        }
    }
}
