using Microsoft.Data.SqlClient;

namespace BasetWeb
{
    public class TestDatabaseConnection
    {
        public static void TestConnection()
        {
            string connectionString = "Server=localhost;Database=BasetDB;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=30;";
            
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    Console.WriteLine("✅ الاتصال بقاعدة البيانات نجح");
                    
                    // اختبار عدد المنتجات
                    using (var command = new SqlCommand("SELECT COUNT(*) FROM Products WHERE IsActive = 1", connection))
                    {
                        var productsCount = command.ExecuteScalar();
                        Console.WriteLine($"📦 عدد المنتجات: {productsCount}");
                    }
                    
                    // اختبار عدد العملاء
                    using (var command = new SqlCommand("SELECT COUNT(*) FROM Customers WHERE IsActive = 1", connection))
                    {
                        var customersCount = command.ExecuteScalar();
                        Console.WriteLine($"👥 عدد العملاء: {customersCount}");
                    }
                    
                    // اختبار عدد الطلبات
                    using (var command = new SqlCommand("SELECT COUNT(*) FROM Orders", connection))
                    {
                        var ordersCount = command.ExecuteScalar();
                        Console.WriteLine($"📋 عدد الطلبات: {ordersCount}");
                    }
                    
                    // اختبار إجمالي المبيعات
                    using (var command = new SqlCommand("SELECT ISNULL(SUM(NetAmount), 0) FROM Orders WHERE PaymentStatus = N'مدفوع'", connection))
                    {
                        var totalSales = command.ExecuteScalar();
                        Console.WriteLine($"💰 إجمالي المبيعات: {totalSales}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في الاتصال: {ex.Message}");
            }
        }
    }
}