using BasetWeb.Models;
using Newtonsoft.Json.Linq;

namespace BasetWeb.Services
{
    public class SqlDatabaseService
    {
        private readonly IConfiguration _configuration;
        private const string SHEETY_URL =
            "https://api.sheety.co/e0710ea994f40852356fe2c9b8ba0b46/اصناف الهدى/sheet2";

        public SqlDatabaseService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ================= PRODUCTS =================

        public async Task<List<Product>> GetAllProductsAsync()
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");

                var json = await client.GetStringAsync(SHEETY_URL);
                var root = JObject.Parse(json);
                var items = root["sheet2"] as JArray;

                var list = new List<Product>();
                if (items == null)
                    return list;

                foreach (var x in items)
                {
                    list.Add(new Product
                    {
                        Id = x.Value<int?>("id") ?? 0,
                        Name = x.Value<string>("إسم الصنف") ?? string.Empty,
                        Category = x.Value<string>("فئه الصنف") ?? string.Empty,
                        Price = x.Value<decimal?>("سعر البيع") ?? 0,
                        AvailableQuantity = x.Value<int?>("stock") ?? 0,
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

        public Task<Product?> GetProductByIdAsync(int id)
        {
            var list = GetAllProductsAsync().GetAwaiter().GetResult();
            return Task.FromResult(list.FirstOrDefault(p => p.Id == id));
        }

        public Task UpdateProductInDatabaseAsync(Product p)
            => Task.CompletedTask;

        public Task DeleteProductAsync(int id)
            => Task.CompletedTask;

        // ================= CUSTOMERS =================

        public Task<Customer?> GetCustomerByPhoneAsync(string phone)
            => Task.FromResult<Customer?>(null);

        public Task<int> AddCustomerAsync(Customer c)
            => Task.FromResult(0);

        // ================= ORDERS =================

        public Task<int> CreateOrderAsync(string phone, decimal total, string status)
            => Task.FromResult(0);

        public Task AddOrderItemAsync(int orderId, int productId, string name, int qty, decimal price)
            => Task.CompletedTask;

        public Task<CustomerOrder?> GetOrderByIdAsync(int id)
            => Task.FromResult<CustomerOrder?>(null);

        public Task<List<CustomerOrder>> GetAllOrdersAsync()
            => Task.FromResult(new List<CustomerOrder>());

        public Task<List<CustomerOrder>> GetOrdersByStatusAsync(string status)
            => Task.FromResult(new List<CustomerOrder>());

        public Task<List<CustomerOrder>> GetOrdersByPhoneNumberAsync(string phone)
            => Task.FromResult(new List<CustomerOrder>());

        public Task UpdateOrderStatusAsync(int id, string status)
            => Task.CompletedTask;
    }
}
