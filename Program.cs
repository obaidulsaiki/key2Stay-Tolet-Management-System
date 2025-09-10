using Microsoft.EntityFrameworkCore;
using MyMvcApp.Models; 
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using MyMvcApp.Services;
// Add this using statement for QuestPDF
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Set the QuestPDF license type before building the app
QuestPDF.Settings.License = LicenseType.Community;

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure EF Core with MySQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));
// for email verification 
builder.Services.AddScoped<EmailService>();

// Configure Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/User/Login"; // Where to redirect unauthenticated users
        options.AccessDeniedPath = "/Home/AccessDenied"; // Page for users who are logged in but don't have the right role
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// These two lines are crucial and must be in this order.
app.UseAuthentication(); // First, figure out WHO the user is from the cookie.
app.UseAuthorization();  // THEN, check WHAT the user is allowed to do.

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

