using Microsoft.AspNetCore.Identity;

namespace Blog.Web.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedUsers(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            IHostEnvironment environment,
            ILogger logger)
        {
            // 1. Ensure roles exist
            string[] roles = { "Admin", "SuperAdmin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Create SuperAdmin user
            var superAdminEmail = "superadmin@bloggie.com";

            var existingUser = await userManager.FindByEmailAsync(superAdminEmail);
            if (existingUser == null)
            {
                var user = new IdentityUser
                {
                    UserName = superAdminEmail,
                    Email = superAdminEmail,
                    EmailConfirmed = true
                };

                var password = configuration["Seed:SuperAdminPassword"];
                if (string.IsNullOrWhiteSpace(password))
                {
                    if (!environment.IsDevelopment())
                    {
                        logger.LogWarning("Seed:SuperAdminPassword is not set. The SuperAdmin account was not created.");
                        return;
                    }

                    password = "Superadmin@123";
                }

                var result = await userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "SuperAdmin");
                    await userManager.AddToRoleAsync(user, "Admin");
                    await userManager.AddToRoleAsync(user, "User");
                }
            }
        }
    }
}
