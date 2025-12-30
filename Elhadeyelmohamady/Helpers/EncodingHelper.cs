using System.Text;

namespace BasetWeb.Helpers
{
    public static class EncodingHelper
    {
        /// <summary>
        /// إصلاح ترميز النص العربي
        /// </summary>
        /// <param name="text">النص المراد إصلاحه</param>
        /// <returns>النص بالترميز الصحيح</returns>
        public static string FixArabicEncoding(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            try
            {
                // التحقق من وجود رموز ترميز خاطئة
                if (text.Contains("Ø") || text.Contains("Ù") || text.Contains("Ú") || 
                    text.Contains("Û") || text.Contains("Ü") || text.Contains("Ý") ||
                    text.Contains("Þ") || text.Contains("ß") || text.Contains("à") ||
                    text.Contains("á") || text.Contains("â") || text.Contains("ã") ||
                    text.Contains("ä") || text.Contains("å") || text.Contains("æ") ||
                    text.Contains("ç") || text.Contains("è") || text.Contains("é") ||
                    text.Contains("ê") || text.Contains("ë") || text.Contains("ì") ||
                    text.Contains("í") || text.Contains("î") || text.Contains("ï"))
                {
                    // محاولة تحويل من Windows-1256 إلى UTF-8
                    var windows1256 = Encoding.GetEncoding("Windows-1256");
                    var utf8 = Encoding.UTF8;
                    
                    var bytes = windows1256.GetBytes(text);
                    return utf8.GetString(bytes);
                }

                // إذا كان النص يحتوي على رموز ISO-8859-1
                if (text.Any(c => c > 127 && c < 256))
                {
                    var iso88591 = Encoding.GetEncoding("ISO-8859-1");
                    var utf8 = Encoding.UTF8;
                    
                    var bytes = iso88591.GetBytes(text);
                    return utf8.GetString(bytes);
                }

                return text;
            }
            catch
            {
                return text;
            }
        }

        /// <summary>
        /// تحويل النص إلى UTF-8 بشكل آمن
        /// </summary>
        /// <param name="text">النص المراد تحويله</param>
        /// <returns>النص بترميز UTF-8</returns>
        public static string EnsureUtf8(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            try
            {
                var utf8Bytes = Encoding.UTF8.GetBytes(text);
                return Encoding.UTF8.GetString(utf8Bytes);
            }
            catch
            {
                return text;
            }
        }

        /// <summary>
        /// التحقق من صحة الترميز العربي
        /// </summary>
        /// <param name="text">النص المراد فحصه</param>
        /// <returns>true إذا كان الترميز صحيح</returns>
        public static bool IsValidArabicEncoding(string text)
        {
            if (string.IsNullOrEmpty(text))
                return true;

            // التحقق من وجود الأحرف العربية الصحيحة
            var arabicRange = text.Any(c => c >= 0x0600 && c <= 0x06FF);
            
            // التحقق من عدم وجود رموز ترميز خاطئة
            var hasInvalidChars = text.Contains("Ø") || text.Contains("Ù") || 
                                 text.Contains("Ú") || text.Contains("Û");

            return arabicRange && !hasInvalidChars;
        }
    }
}