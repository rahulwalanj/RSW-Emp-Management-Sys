using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using rsw_Emp_Managment.Models;
using System;
using System.Threading.Tasks;

namespace rsw_Emp_Managment.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // 1️ Define roles
            string[] roleNames = { "Admin", "HR", "User" };

            // 2️  Create roles if they do not exist
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 3️ Create default ADMIN user
            string adminEmail = "admin@rsw.com";
            string adminPassword = "Admin@123";  // You can change later

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    // assign Admin role
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}
