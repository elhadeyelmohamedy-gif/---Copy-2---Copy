using BasetWeb.Helpers;

namespace BasetWeb.Extensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// إصلاح ترميز النص العربي
        /// </summary>
        /// <param name="text">النص المراد إصلاحه</param>
        /// <returns>النص بالترميز الصحيح</returns>
        public static string FixArabicEncoding(this string text)
        {
            return EncodingHelper.FixArabicEncoding(text);
        }

        /// <summary>
        /// التأكد من ترميز UTF-8
        /// </summary>
        /// <param name="text">النص المراد تحويله</param>
        /// <returns>النص بترميز UTF-8</returns>
        public static string EnsureUtf8(this string text)
        {
            return EncodingHelper.EnsureUtf8(text);
        }

        /// <summary>
        /// التحقق من صحة الترميز العربي
        /// </summary>
        /// <param name="text">النص المراد فحصه</param>
        /// <returns>true إذا كان الترميز صحيح</returns>
        public static bool IsValidArabicEncoding(this string text)
        {
            return EncodingHelper.IsValidArabicEncoding(text);
        }
    }
}