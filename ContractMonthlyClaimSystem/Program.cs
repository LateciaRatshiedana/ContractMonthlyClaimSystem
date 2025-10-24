using System;
using ContractMonthlyClaimSystem.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("CMCSDatabase"));

// Add session BEFORE building the app
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Seed database (users + sample claim)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Seed users if none exist
    if (!context.UserAccounts.Any())
    {
        context.UserAccounts.Add(new UserAccount
        {
            Username = "coordinator1",
            Password = "password123",
            Role = "Coordinator"
        });

        context.UserAccounts.Add(new UserAccount
        {
            Username = "lecturer1",
            Password = "password123",
            Role = "Lecturer"
        });

        context.SaveChanges();
    }

    // Seed a sample claim if none exist
    if (!context.Claims.Any())
    {
        context.Claims.Add(new Claim
        {
            LecturerID = "L001",
            MonthYear = "2025-10",
            TotalHours = 10,
            TotalAmount = 2500,
            Status = "Pending"
        });
        context.SaveChanges();
    }
}

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Add session middleware AFTER building the app
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();




