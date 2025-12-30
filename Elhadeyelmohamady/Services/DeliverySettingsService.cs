using Microsoft.Data.SqlClient;
using BasetWeb.Extensions;

namespace BasetWeb.Services
{
    public class DeliverySettingsService
    {
        private readonly string _connectionString;
        private readonly ILogger<DeliverySettingsService> _logger;

        public DeliverySettingsService(IConfiguration configuration, ILogger<DeliverySettingsService> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            _logger = logger;
        }

        /// <summary>
        /// جلب قيمة إعداد معين
        /// </summary>
        public async Task<string?> GetSettingAsync(string key)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("SELECT SettingValue FROM DeliverySettings WHERE SettingKey = @Key AND IsActive = 1", connection))
                    {
                        command.Parameters.AddWithValue("@Key", key);
                        var result = await command.ExecuteScalarAsync();
                        return result?.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في جلب الإعداد {Key}", key);
                return null;
            }
        }

        /// <summary>
        /// تحديث قيمة إعداد معين
        /// </summary>
        public async Task<bool> UpdateSettingAsync(string key, string value)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("UPDATE DeliverySettings SET SettingValue = @Value, ModifiedDate = GETDATE() WHERE SettingKey = @Key", connection))
                    {
                        command.Parameters.AddWithValue("@Key", key);
                        command.Parameters.AddWithValue("@Value", value);
                        var rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تحديث الإعداد {Key}", key);
                return false;
            }
        }

        /// <summary>
        /// جلب جميع الإعدادات النشطة
        /// </summary>
        public async Task<Dictionary<string, string>> GetAllSettingsAsync()
        {
            var settings = new Dictionary<string, string>();
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("SELECT SettingKey, SettingValue FROM DeliverySettings WHERE IsActive = 1", connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                settings[reader.GetString("SettingKey")] = reader.GetString("SettingValue");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في جلب جميع الإعدادات");
            }
            return settings;
        }

        /// <summary>
        /// التحقق من تفعيل خدمة التوصيل
        /// </summary>
        public async Task<bool> IsDeliveryEnabledAsync()
        {
            var setting = await GetSettingAsync("DeliveryEnabled");
            return bool.TryParse(setting, out bool result) && result;
        }

        /// <summary>
        /// جلب تنويه رسوم التوصيل
        /// </summary>
        public async Task<string> GetDeliveryNoticeAsync()
        {
            var notice = await GetSettingAsync("DeliveryNotice");
            return notice ?? "رسوم التوصيل تختلف حسب المنطقة والكمية. سيتم تحديد الرسوم عند تأكيد الطلب.";
        }

        /// <summary>
        /// جلب الحد الأدنى للطلب للحصول على توصيل مجاني
        /// </summary>
        public async Task<decimal> GetMinOrderForFreeDeliveryAsync()
        {
            var setting = await GetSettingAsync("MinOrderForFreeDelivery");
            return decimal.TryParse(setting, out decimal result) ? result : 1000m;
        }

        /// <summary>
        /// جلب رسوم التوصيل الافتراضية
        /// </summary>
        public async Task<decimal> GetDefaultDeliveryFeeAsync()
        {
            var setting = await GetSettingAsync("DefaultDeliveryFee");
            return decimal.TryParse(setting, out decimal result) ? result : 50m;
        }

        /// <summary>
        /// جلب رسالة التواصل لرسوم التوصيل
        /// </summary>
        public async Task<string> GetContactForDeliveryAsync()
        {
            var contact = await GetSettingAsync("ContactForDelivery");
            return contact ?? "للاستفسار عن رسوم التوصيل، يرجى التواصل معنا.";
        }

        /// <summary>
        /// حساب رسوم التوصيل بناءً على قيمة الطلب
        /// </summary>
        public async Task<decimal> CalculateDeliveryFeeAsync(decimal orderTotal)
        {
            if (!await IsDeliveryEnabledAsync())
                return 0;

            var minOrderForFree = await GetMinOrderForFreeDeliveryAsync();
            if (orderTotal >= minOrderForFree)
                return 0; // توصيل مجاني

            return await GetDefaultDeliveryFeeAsync();
        }

        /// <summary>
        /// التحقق من أهلية الطلب للتوصيل المجاني
        /// </summary>
        public async Task<bool> IsEligibleForFreeDeliveryAsync(decimal orderTotal)
        {
            var minOrderForFree = await GetMinOrderForFreeDeliveryAsync();
            return orderTotal >= minOrderForFree;
        }
    }
}
