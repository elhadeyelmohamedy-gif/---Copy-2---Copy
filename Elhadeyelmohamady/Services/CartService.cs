using BasetWeb.Models;
using Microsoft.Data.SqlClient;
using BasetWeb.Extensions;

namespace BasetWeb.Services
{
    public class CartService
    {
        private readonly ILogger<CartService> _logger;
        private readonly string _connectionString;
        private static readonly Dictionary<string, Cart> _carts = new Dictionary<string, Cart>();

        public CartService(ILogger<CartService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public Cart GetCart(string phoneNumber)
        {
            try
            {
                return GetCartFromDatabaseAsync(phoneNumber).Result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في جلب السلة من قاعدة البيانات للمستخدم {PhoneNumber}", phoneNumber);

                // Fallback للذاكرة المؤقتة
                if (!_carts.ContainsKey(phoneNumber))
                {
                    _carts[phoneNumber] = new Cart
                    {
                        Id = _carts.Count + 1,
                        PhoneNumber = phoneNumber
                    };
                }
                return _carts[phoneNumber];
            }
        }

        public void AddToCart(string phoneNumber, Product product, int quantity = 1)
        {
            try
            {
                AddToCartDatabaseAsync(phoneNumber, product, quantity).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في إضافة المنتج إلى قاعدة البيانات، استخدام الذاكرة المؤقتة");

                // Fallback للذاكرة المؤقتة
                var cart = GetCart(phoneNumber);

                var existingItem = cart.Items.FirstOrDefault(item => item.ProductId == product.Id);

                if (existingItem != null)
                {
                    existingItem.Quantity += quantity;
                }
                else
                {
                    cart.Items.Add(new CartItem
                    {
                        Id = cart.Items.Count + 1,
                        CartId = cart.Id,
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Price = product.Price,
                        Quantity = quantity,
                        ImageUrl = product.ImageUrl,
                        Category = product.Category
                    });
                }

                cart.ModifiedDate = DateTime.Now;
            }

            _logger.LogInformation("تم إضافة المنتج {ProductName} إلى سلة العميل {PhoneNumber}", product.Name, phoneNumber);
        }

        public void UpdateCartItem(string phoneNumber, int productId, int quantity)
        {
            try
            {
                UpdateCartItemDatabaseAsync(phoneNumber, productId, quantity).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تحديث عنصر السلة في قاعدة البيانات، استخدام الذاكرة المؤقتة");

                // Fallback للذاكرة المؤقتة
                var cart = GetCart(phoneNumber);
                var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

                if (item != null)
                {
                    if (quantity <= 0)
                    {
                        cart.Items.Remove(item);
                    }
                    else
                    {
                        item.Quantity = quantity;
                    }

                    cart.ModifiedDate = DateTime.Now;
                }
            }

            _logger.LogInformation("تم تحديث كمية المنتج {ProductId} في سلة العميل {PhoneNumber}", productId, phoneNumber);
        }

        public void RemoveFromCart(string phoneNumber, int productId)
        {
            try
            {
                RemoveFromCartDatabaseAsync(phoneNumber, productId).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في حذف المنتج من السلة في قاعدة البيانات، استخدام الذاكرة المؤقتة");

                // Fallback للذاكرة المؤقتة
                var cart = GetCart(phoneNumber);
                var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

                if (item != null)
                {
                    cart.Items.Remove(item);
                    cart.ModifiedDate = DateTime.Now;
                }
            }

            _logger.LogInformation("تم حذف المنتج {ProductId} من سلة العميل {PhoneNumber}", productId, phoneNumber);
        }

        public void ClearCart(string phoneNumber)
        {
            try
            {
                ClearCartDatabaseAsync(phoneNumber).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في مسح السلة من قاعدة البيانات، استخدام الذاكرة المؤقتة");
                var cart = GetCart(phoneNumber);
                cart.Items.Clear();
                cart.ModifiedDate = DateTime.Now;
            }
            _logger.LogInformation("تم مسح سلة العميل {PhoneNumber}", phoneNumber);
        }

        public int GetCartItemsCount(string phoneNumber)
        {
            var cart = GetCart(phoneNumber);
            return cart.TotalItems;
        }

        public decimal GetCartTotal(string phoneNumber)
        {
            var cart = GetCart(phoneNumber);
            return cart.TotalAmount;
        }

        #region Database Methods

        private async Task AddToCartDatabaseAsync(string phoneNumber, Product product, int quantity)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // جلب أو إنشاء السلة
                    int cartId;
                    using (var command = new SqlCommand("SELECT CartID FROM Carts WHERE PhoneNumber = @PhoneNumber", connection))
                    {
                        command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                        var result = await command.ExecuteScalarAsync();

                        if (result != null)
                        {
                            cartId = (int)result;
                        }
                        else
                        {
                            // إنشاء سلة جديدة
                            using (var insertCommand = new SqlCommand("INSERT INTO Carts (PhoneNumber) OUTPUT INSERTED.CartID VALUES (@PhoneNumber)", connection))
                            {
                                insertCommand.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                                cartId = (int)await insertCommand.ExecuteScalarAsync();
                            }
                        }
                    }

                    // التحقق من وجود المنتج في السلة
                    using (var command = new SqlCommand("SELECT CartItemID, Quantity FROM CartItems WHERE CartID = @CartID AND ProductID = @ProductID", connection))
                    {
                        command.Parameters.AddWithValue("@CartID", cartId);
                        command.Parameters.AddWithValue("@ProductID", product.Id);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                // تحديث الكمية
                                var cartItemId = reader.GetInt32("CartItemID");
                                var currentQuantity = reader.GetInt32("Quantity");
                                reader.Close();

                                using (var updateCommand = new SqlCommand("UPDATE CartItems SET Quantity = @Quantity WHERE CartItemID = @CartItemID", connection))
                                {
                                    updateCommand.Parameters.AddWithValue("@CartItemID", cartItemId);
                                    updateCommand.Parameters.AddWithValue("@Quantity", currentQuantity + quantity);
                                    await updateCommand.ExecuteNonQueryAsync();
                                }
                            }
                            else
                            {
                                reader.Close();

                                // إضافة عنصر جديد
                                using (var insertCommand = new SqlCommand("INSERT INTO CartItems (CartID, ProductID, Quantity, Price) VALUES (@CartID, @ProductID, @Quantity, @Price)", connection))
                                {
                                    insertCommand.Parameters.AddWithValue("@CartID", cartId);
                                    insertCommand.Parameters.AddWithValue("@ProductID", product.Id);
                                    insertCommand.Parameters.AddWithValue("@Quantity", quantity);
                                    insertCommand.Parameters.AddWithValue("@Price", product.Price);
                                    await insertCommand.ExecuteNonQueryAsync();
                                }
                            }
                        }
                    }

                    // تحديث تاريخ تعديل السلة
                    using (var command = new SqlCommand("UPDATE Carts SET ModifiedDate = GETDATE() WHERE CartID = @CartID", connection))
                    {
                        command.Parameters.AddWithValue("@CartID", cartId);
                        await command.ExecuteNonQueryAsync();
                    }
                }

                _logger.LogInformation("تم حفظ المنتج {ProductName} في سلة قاعدة البيانات للمستخدم {PhoneNumber}", product.Name, phoneNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في حفظ المنتج في سلة قاعدة البيانات");
                throw;
            }
        }

        private async Task<Cart> GetCartFromDatabaseAsync(string phoneNumber)
        {
            var cart = new Cart { PhoneNumber = phoneNumber };

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // جلب السلة
                    using (var command = new SqlCommand("SELECT CartID, CreatedDate, ModifiedDate FROM Carts WHERE PhoneNumber = @PhoneNumber", connection))
                    {
                        command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                cart.Id = reader.GetInt32("CartID");
                                cart.CreatedDate = reader.GetDateTime("CreatedDate");
                                cart.ModifiedDate = reader.GetDateTime("ModifiedDate");
                            }
                        }
                    }

                    // إذا لم توجد السلة، إنشاؤها
                    if (cart.Id == 0)
                    {
                        using (var command = new SqlCommand("INSERT INTO Carts (PhoneNumber) OUTPUT INSERTED.CartID VALUES (@PhoneNumber)", connection))
                        {
                            command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                            cart.Id = (int)await command.ExecuteScalarAsync();
                            cart.CreatedDate = DateTime.Now;
                            cart.ModifiedDate = DateTime.Now;
                        }
                    }

                    // جلب عناصر السلة
                    using (var command = new SqlCommand(@"
                        SELECT ci.CartItemID, ci.ProductID, ci.Quantity, ci.Price, ci.AddedDate,
                               p.ProductName, p.ImageURL, cat.CategoryName
                        FROM CartItems ci
                        INNER JOIN Products p ON ci.ProductID = p.ProductID
                        LEFT JOIN Categories cat ON p.CategoryID = cat.CategoryID
                        WHERE ci.CartID = @CartID", connection))
                    {
                        command.Parameters.AddWithValue("@CartID", cart.Id);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                cart.Items.Add(new CartItem
                                {
                                    Id = reader.GetInt32("CartItemID"),
                                    CartId = cart.Id,
                                    ProductId = reader.GetInt32("ProductID"),
                                    ProductName = reader.GetString("ProductName"),
                                    Price = reader.GetDecimal("Price"),
                                    Quantity = reader.GetInt32("Quantity"),
                                    ImageUrl = reader.IsDBNull("ImageURL") ? null : reader.GetString("ImageURL"),
                                    Category = reader.IsDBNull("CategoryName") ? null : reader.GetString("CategoryName"),
                                    AddedDate = reader.GetDateTime("AddedDate")
                                });
                            }
                        }
                    }
                }

                _logger.LogInformation("تم جلب السلة من قاعدة البيانات للمستخدم {PhoneNumber} - عدد العناصر: {ItemCount}", phoneNumber, cart.Items.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في جلب السلة من قاعدة البيانات للمستخدم {PhoneNumber}", phoneNumber);
                throw;
            }

            return cart;
        }

        private async Task UpdateCartItemDatabaseAsync(string phoneNumber, int productId, int quantity)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // جلب CartID
                    int cartId;
                    using (var command = new SqlCommand("SELECT CartID FROM Carts WHERE PhoneNumber = @PhoneNumber", connection))
                    {
                        command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                        var result = await command.ExecuteScalarAsync();
                        if (result == null) return;
                        cartId = (int)result;
                    }

                    if (quantity <= 0)
                    {
                        // حذف العنصر
                        using (var command = new SqlCommand("DELETE FROM CartItems WHERE CartID = @CartID AND ProductID = @ProductID", connection))
                        {
                            command.Parameters.AddWithValue("@CartID", cartId);
                            command.Parameters.AddWithValue("@ProductID", productId);
                            await command.ExecuteNonQueryAsync();
                        }
                    }
                    else
                    {
                        // تحديث الكمية
                        using (var command = new SqlCommand("UPDATE CartItems SET Quantity = @Quantity WHERE CartID = @CartID AND ProductID = @ProductID", connection))
                        {
                            command.Parameters.AddWithValue("@CartID", cartId);
                            command.Parameters.AddWithValue("@ProductID", productId);
                            command.Parameters.AddWithValue("@Quantity", quantity);
                            await command.ExecuteNonQueryAsync();
                        }
                    }

                    // تحديث تاريخ تعديل السلة
                    using (var command = new SqlCommand("UPDATE Carts SET ModifiedDate = GETDATE() WHERE CartID = @CartID", connection))
                    {
                        command.Parameters.AddWithValue("@CartID", cartId);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تحديث عنصر السلة في قاعدة البيانات");
                throw;
            }
        }

        private async Task RemoveFromCartDatabaseAsync(string phoneNumber, int productId)
        {
            await UpdateCartItemDatabaseAsync(phoneNumber, productId, 0);
        }

        private async Task ClearCartDatabaseAsync(string phoneNumber)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    int cartId;
                    using (var command = new SqlCommand("SELECT CartID FROM Carts WHERE PhoneNumber = @PhoneNumber", connection))
                    {
                        command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                        var result = await command.ExecuteScalarAsync();
                        if (result == null) return;
                        cartId = (int)result;
                    }

                    using (var command = new SqlCommand("DELETE FROM CartItems WHERE CartID = @CartID", connection))
                    {
                        command.Parameters.AddWithValue("@CartID", cartId);
                        await command.ExecuteNonQueryAsync();
                    }

                    using (var command = new SqlCommand("UPDATE Carts SET ModifiedDate = GETDATE() WHERE CartID = @CartID", connection))
                    {
                        command.Parameters.AddWithValue("@CartID", cartId);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في مسح السلة من قاعدة البيانات");
                throw;
            }
        }

        #endregion
    }
}