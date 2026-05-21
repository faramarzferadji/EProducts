using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MyScalar1.Auth.Models;

namespace MyScalar1.Auth.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminUser(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Define only two roles: Admin and Customer
            string[] roleNames = { "Admin", "Customer" };

            // Create roles if they don't exist
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                    Console.WriteLine($"Role '{roleName}' created successfully.");
                }
            }

            // Create a default admin user
            var adminEmail = "admin@myscalar.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Name = "System Administrator",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, "Admin@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                    Console.WriteLine($"Admin user created successfully: {adminEmail}");
                    Console.WriteLine("Default password: Admin@123");
                }
            }
        }
    }
}
