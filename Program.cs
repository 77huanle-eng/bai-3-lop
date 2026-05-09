using bai_3_lop.Middleware;
using bai_3_lop.Services;

var builder = WebApplication.CreateBuilder(args);

// ═══════════════════════════════════════════════════════════════
// SERVICES — Dependency Injection
// ═══════════════════════════════════════════════════════════════

builder.Services.AddControllersWithViews();

// Đăng ký StudentService dạng Singleton (bộ đếm cần sống suốt vòng đời app)
builder.Services.AddSingleton<IStudentService, StudentService>();

// Thêm TempData provider dùng Session (bền hơn Cookie TempData)
builder.Services.AddSession(options =>
{
    options.IdleTimeout        = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly    = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite    = SameSiteMode.Strict;
});

// Cấu hình response caching
builder.Services.AddResponseCaching();

// ═══════════════════════════════════════════════════════════════
// BUILD
// ═══════════════════════════════════════════════════════════════
var app = builder.Build();

// ═══════════════════════════════════════════════════════════════
// MIDDLEWARE PIPELINE
// ═══════════════════════════════════════════════════════════════

// 1. Global exception handler (phải đặt đầu tiên)
app.UseGlobalExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // HSTS: 30 ngày (production)
    app.UseHsts();
}

// 2. Security headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "SAMEORIGIN");
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
    await next();
});

// 3. HTTP pipeline
app.UseHttpsRedirection();
app.UseResponseCaching();
app.UseSession();
app.UseRouting();
app.UseAuthorization();

// 4. Static files
app.MapStaticAssets();

// 5. Routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
