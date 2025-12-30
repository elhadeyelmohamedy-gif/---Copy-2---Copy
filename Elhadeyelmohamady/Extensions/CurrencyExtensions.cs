using System.Globalization;

namespace BasetWeb.Extensions
{
    public static class CurrencyExtensions
    {
        private static readonly CultureInfo EgyptianCulture;

        static CurrencyExtensions()
        {
            EgyptianCulture = new CultureInfo("ar-EG");
            EgyptianCulture.NumberFormat.CurrencySymbol = "ج.م";
            EgyptianCulture.NumberFormat.CurrencyDecimalDigits = 2;
            EgyptianCulture.NumberFormat.CurrencyPositivePattern = 3; // n $
            EgyptianCulture.NumberFormat.CurrencyNegativePattern = 8; // -n $
        }

        public static string ToEgyptianCurrency(this decimal amount)
        {
            return amount.ToString("C", EgyptianCulture);
        }

        public static string ToEgyptianCurrency(this double amount)
        {
            return ((decimal)amount).ToEgyptianCurrency();
        }

        public static string ToEgyptianCurrency(this float amount)
        {
            return ((decimal)amount).ToEgyptianCurrency();
        }

        public static string ToEgyptianCurrency(this int amount)
        {
            return ((decimal)amount).ToEgyptianCurrency();
        }
    }
}