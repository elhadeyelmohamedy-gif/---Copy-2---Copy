using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BasetWeb.Helpers
{
    public static class HtmlHelpers
    {
        /// <summary>
        /// عرض النص العربي بالترميز الصحيح
        /// </summary>
        /// <param name="htmlHelper">HTML Helper</param>
        /// <param name="text">النص المراد عرضه</param>
        /// <returns>النص بالترميز الصحيح</returns>
        public static IHtmlContent DisplayArabicText(this IHtmlHelper htmlHelper, string text)
        {
            if (string.IsNullOrEmpty(text))
                return new HtmlString("");

            var fixedText = EncodingHelper.FixArabicEncoding(text);
            return new HtmlString(System.Web.HttpUtility.HtmlEncode(fixedText));
        }

        /// <summary>
        /// عرض النص العربي الخام بالترميز الصحيح (بدون HTML encoding)
        /// </summary>
        /// <param name="htmlHelper">HTML Helper</param>
        /// <param name="text">النص المراد عرضه</param>
        /// <returns>النص بالترميز الصحيح</returns>
        public static IHtmlContent RawArabicText(this IHtmlHelper htmlHelper, string text)
        {
            if (string.IsNullOrEmpty(text))
                return new HtmlString("");

            var fixedText = EncodingHelper.FixArabicEncoding(text);
            return new HtmlString(fixedText);
        }
    }
}