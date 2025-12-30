using System.Text;

namespace BasetWeb.Middleware
{
    public class EncodingMiddleware
    {
        private readonly RequestDelegate _next;

        public EncodingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // تعيين ترميز UTF-8 للاستجابة
            context.Response.Headers.Add("Content-Type", "text/html; charset=utf-8");
            
            // تعيين ترميز UTF-8 للطلب
            if (context.Request.ContentType != null && 
                context.Request.ContentType.Contains("application/x-www-form-urlencoded"))
            {
                context.Request.Headers.Add("Accept-Charset", "utf-8");
            }

            await _next(context);
        }
    }

    public static class EncodingMiddlewareExtensions
    {
        public static IApplicationBuilder UseEncodingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<EncodingMiddleware>();
        }
    }
}