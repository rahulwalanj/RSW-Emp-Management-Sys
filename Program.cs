using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using rsw_Emp_Managment.Data;
using rsw_Emp_Managment.Models;

var builder = WebApplication.CreateBuilder(args);


//DbContext  connection string

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbms")));


//--------------------------------------------------------------------------
// For Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()//(options =>
//{
//    // optional: tweak password rules if you want
//    //options.Password.RequireDigit = true;
//    //options.Password.RequiredLength = 6;
//    //options.Password.RequireNonAlphanumeric = false;
//    //options.Password.RequireUppercase = true;
//    //options.Password.RequireLowercase = true;
//})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();
//--------------------------------------------------------------------------
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
//important for identity and Login
app.UseAuthentication();
app.UseAuthorization();
// Map controller routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//for identity UI
app.MapRazorPages();
// Optional: seed roles and admin user (call your seeder here)
// using (var scope = app.Services.CreateScope())
// {
//     var services = scope.ServiceProvider;
//     DbInitializer.SeedRolesAndAdminAsync(services).GetAwaiter().GetResult();
// }

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        // Seed roles + admin user
        await DbInitializer.SeedRolesAndAdminAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}
await app.RunAsync();
