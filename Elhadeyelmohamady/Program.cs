using Microsoft.Data.SqlClient;
using System.Globalization;
using System.Text;
using BasetWeb.Middleware;
using BasetWeb.Services;


// دعم الترميز العربي
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

// =====================
// Services
// =====================

// Razor Pages
builder.Services.AddRazorPages();

// الثقافة العربية (مصر)
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "ar-EG" };
    options.SetDefaultCulture("ar-EG")
        .AddSupportedCultures(supportedCultures)
        .AddSupportedUICultures(supportedCultures);
});

// JSON عربي
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.Encoder =
        System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
});

// Authentication
builder.Services.AddAuthentication("Cookies")
    .AddCookie(options =>
    {
        options.Cookie.Name = "BasetWebAuth";
        options.LoginPath = "/Login";
        options.LogoutPath = "/Logout";
        options.AccessDeniedPath = "/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(3);
    });

// =====================
// Dependency Injection
// =====================

// خدماتك الحالية
builder.Services.AddScoped<BasetWeb.Services.DatabaseService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<SqlDatabaseService>();
builder.Services.AddScoped<BasetWeb.Services.XmlService>();
builder.Services.AddScoped<BasetWeb.Services.QrCodeService>();
builder.Services.AddSingleton<BasetWeb.Services.AuthService>();
builder.Services.AddSingleton<BasetWeb.Services.CartService>();
builder.Services.AddSingleton<BasetWeb.Services.CurrencyService>();
builder.Services.AddScoped<BasetWeb.Services.DeliverySettingsService>();

var app = builder.Build();

// =====================
// Middleware pipeline
// =====================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Middleware خاص بالترميز العربي
app.UseEncodingMiddleware();

app.UseStaticFiles();   // ← هذا هو البديل الصحيح
app.UseRouting();

// تفعيل الثقافة
app.UseRequestLocalization();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();    // ← وهذا البديل الثاني الصحيح

app.Run();
