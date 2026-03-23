using GFY_GymForYou.Models;
using GFY_GymForYou.UtilityTools;
using GFY_TrainerService.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("GatewayClient", client =>
{
    client.BaseAddress = new Uri("http://localhost:5214/apigateway/Food/");
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddSessionStateTempDataProvider();

// Đăng ký HttpClient như một singleton với timeout cố định
builder.Services.AddSingleton<HttpClient>(sp =>
{
    var httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(30) // Đặt timeout tại đây
    };
    return httpClient;
});

builder.Services.AddDbContext<GymForYouDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("MyDatabase"));
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(3);
    options.LoginPath = "/Authentication/Login";
    options.AccessDeniedPath = "/Authentication/AccessDenied";
})
.AddGoogle("Google", options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    options.CallbackPath = "/signin-google";
})
.AddJwtBearer("Jwt", options =>
{
    options.Authority = "http://localhost:5214";
    options.Audience = "http://localhost:5214";
    options.RequireHttpsMetadata = false;
    options.MapInboundClaims = false;
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy =>
        policy.RequireRole("Admin"));
    options.AddPolicy("Trainer", policy =>
        policy.RequireRole("Trainer"));
    options.AddPolicy("Customer", policy =>
        policy.RequireRole("Customer"));
});

builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.JsonSerializerOptions.WriteIndented = true;
});

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    await next();

    var path = context.Request.Path.Value.ToLower();
    if (path.StartsWith("/payment/success") || path.StartsWith("/payment/cancel"))
    {
        return; // Bỏ qua middleware cho các route này
    }

    if (context.Response.StatusCode == 401 || context.Response.StatusCode == 403 || context.Response.StatusCode == 404)
    {
        var user = context.User;

        string redirectPath = "/Error/ErrorPage";

        if (user.Identity?.IsAuthenticated == true)
        {
            if (user.IsInRole("Admin"))
            {
                if (path.StartsWith("/admin"))
                {
                    redirectPath = "/Error/ErrorPage";
                }
            }
            else if (user.IsInRole("User"))
            {
                redirectPath = "/Error/NotFound";
            }
        }

        context.Response.Redirect(redirectPath);
    }
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowAll");
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ChatHub>("/chathub");

// Định nghĩa route rõ ràng cho Payment
app.MapControllerRoute(
    name: "payment",
    pattern: "Payment/{action=Index}/{id?}",
    defaults: new { controller = "Payment" });

// Đảm bảo route mặc định không xung đột
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Authentication}/{action=Login}/{id?}");

app.Run();