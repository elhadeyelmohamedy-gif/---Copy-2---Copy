using System.Globalization;

namespace BasetWeb.Services
{
    public class CurrencyService
    {
        private readonly CultureInfo _egyptianCulture;

        public CurrencyService()
        {
            _egyptianCulture = new CultureInfo("ar-EG");
            
            // تخصيص تنسيق العملة المصرية
            _egyptianCulture.NumberFormat.CurrencySymbol = "ج.م";
            _egyptianCulture.NumberFormat.CurrencyDecimalDigits = 2;
            _egyptianCulture.NumberFormat.CurrencyPositivePattern = 3; // n $
            _egyptianCulture.NumberFormat.CurrencyNegativePattern = 8; // -n $
        }

        public string FormatCurrency(decimal amount)
        {
            return amount.ToString("C", _egyptianCulture);
        }

        public string FormatCurrency(double amount)
        {
            return FormatCurrency((decimal)amount);
        }

        public string FormatCurrency(float amount)
        {
            return FormatCurrency((decimal)amount);
        }

        public string GetCurrencySymbol()
        {
            return "ج.م";
        }

        public string GetCurrencyCode()
        {
            return "EGP";
        }
    }
}