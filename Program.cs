using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SmartCafeteria.Data;
using SmartCafeteria.Hubs;
using SmartCafeteria.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=smart_cafeteria.db";

builder.Services.AddDbContext<CafeteriaDbContext>(options =>
{
    if (connectionString.Contains(".db") || connectionString.Contains(".sqlite"))
    {
        options.UseSqlite(connectionString);
    }
    else
    {
        options.UseSqlServer(connectionString);
    }
});

builder.Services.AddScoped<NotificationService>();

// Authentication configuration
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/CustomerLogin";
        options.AccessDeniedPath = "/Account/CustomerLogin";
        options.Cookie.Name = "SmartCafeteriaAuth";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Auto-create database & seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CafeteriaDbContext>();
    db.Database.EnsureCreated();

    // Ensure Admin account exists and password is set correctly
    var adminUser = db.Users.FirstOrDefault(u => u.Email.ToLower() == "admin@cafeteria.local" || u.Role == "Admin");
    if (adminUser == null)
    {
        adminUser = new SmartCafeteria.Models.User
        {
            FullName = "Chief Cafeteria Administrator",
            Email = "admin@cafeteria.local",
            PasswordHash = CafeteriaDbContext.HashPassword("AdminPass123!"),
            Role = "Admin",
            Status = "Approved",
            CreatedAt = DateTime.UtcNow
        };
        db.Users.Add(adminUser);
    }
    else
    {
        adminUser.Email = "admin@cafeteria.local";
        adminUser.PasswordHash = CafeteriaDbContext.HashPassword("AdminPass123!");
        adminUser.Role = "Admin";
        adminUser.Status = "Approved";
    }

    // Ensure Staff account exists
    var staffUser = db.Users.FirstOrDefault(u => u.Email.ToLower() == "marcus@cafeteria.local");
    if (staffUser == null)
    {
        staffUser = new SmartCafeteria.Models.User
        {
            FullName = "Marcus Tan (Counter Staff)",
            Email = "marcus@cafeteria.localmarcus@cafeteria.local",
            PasswordHash = CafeteriaDbContext.HashPassword("StaffPass123!"),
            Role = "Staff",
            Status = "Approved",
            CreatedAt = DateTime.UtcNow
        };
        db.Users.Add(staffUser);
    }
    else
    {
        staffUser.PasswordHash = CafeteriaDbContext.HashPassword("StaffPass123!");
        staffUser.Status = "Approved";
    }

    // Ensure Customer account exists
    var customerUser = db.Users.FirstOrDefault(u => u.Email.ToLower() == "jane.doe@cafeteria.local");
    if (customerUser == null)
    {
        customerUser = new SmartCafeteria.Models.User
        {
            FullName = "Jane Doe (Customer)",
            Email = "jane.doe@cafeteria.local",
            PasswordHash = CafeteriaDbContext.HashPassword("CustomerPass123!"),
            Role = "Customer",
            Status = "Approved",
            CreatedAt = DateTime.UtcNow
        };
        db.Users.Add(customerUser);
    }
    else
    {
        customerUser.PasswordHash = CafeteriaDbContext.HashPassword("CustomerPass123!");
        customerUser.Status = "Approved";
    }

    // Auto-approve all pending staff accounts in database
    var pendingStaffUsers = db.Users.Where(u => u.Role == "Staff" && u.Status != "Approved").ToList();
    foreach (var staff in pendingStaffUsers)
    {
        staff.Status = "Approved";
    }

    db.SaveChanges();
}

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapHub<CafeteriaHub>("/cafeteriaHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Menu}/{action=Index}/{id?}");

app.Run();
