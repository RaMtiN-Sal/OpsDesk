using Microsoft.AspNetCore.Identity;
using OpsDesk.Models;

namespace OpsDesk.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var sp = scope.ServiceProvider;

            // ۱) نقش‌ها
            var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
            string[] roles = { Roles.Employee, Roles.Technician, Roles.Admin };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // ۲) کاربر Admin
            var config = sp.GetRequiredService<IConfiguration>();
            var email = config["SeedAdmin:Email"];
            var password = config["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;

            var userManager = sp.GetRequiredService<UserManager<IdentityUser>>();
            var admin = await userManager.FindByEmailAsync(email);

            if (admin is null)
            {
                admin = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        "Admin seed failed: " + string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
                await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}
