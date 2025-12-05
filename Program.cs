using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using VirtualEventTicketingSystem.Data;

// -----------------------------
// Create builder
// -----------------------------
var builder = WebApplication.CreateBuilder(args);

// -----------------------------
// Configure Serilog logging
// -----------------------------
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// -----------------------------
// Add MVC controllers with views
// -----------------------------
builder.Services.AddControllersWithViews();

// -----------------------------
// Configure PostgreSQL connection
// -----------------------------
var conn = builder.Configuration.GetConnectionString("DefaultConnection") ??
           Environment.GetEnvironmentVariable("DATABASE_URL") ??
           "Host=localhost;Database=eventsdb;Username=postgres;Password=postgres";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(conn));

// -----------------------------
// Configure Identity with Roles
// -----------------------------
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // adjust as needed
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders(); // required for password reset, email confirmation, etc.

// -----------------------------
// Build app
// -----------------------------
var app = builder.Build();

// -----------------------------
// Ensure database is created and seeded
// -----------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate(); // applies migrations
    DbSeeder.Seed(db);     // your seed method
}

// -----------------------------
// Configure middleware
// -----------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// -----------------------------
// Map default route and Razor Pages
// -----------------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// -----------------------------
// Run the app
// -----------------------------
app.Run();
