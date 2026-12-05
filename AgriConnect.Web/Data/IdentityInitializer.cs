using AgriConnect.Web.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Web.Data
{
    public static class IdentityInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration, ILogger logger)
        {
            var database = services.GetRequiredService<AuthDbContext>();
            await database.Database.MigrateAsync();

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in AppRoles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Could not create the {role} role: {string.Join("; ", result.Errors.Select(error => error.Description))}");
                    }
                }
            }

            var email = configuration["BootstrapAdmin:Email"]?.Trim();
            var password = configuration["BootstrapAdmin:Password"];
            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("No bootstrap administrator is configured. Set BootstrapAdmin:Email and BootstrapAdmin:Password through user secrets or environment variables to initialize the first administrator.");
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Both BootstrapAdmin:Email and BootstrapAdmin:Password must be configured together.");
            }

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(admin, password);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create the bootstrap administrator: {string.Join("; ", createResult.Errors.Select(error => error.Description))}");
                }

                logger.LogInformation("Created bootstrap administrator account {Email}.", email);
            }

            if (!await userManager.IsInRoleAsync(admin, AppRoles.Administrator))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, AppRoles.Administrator);
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not assign the Administrator role to the bootstrap account: {string.Join("; ", roleResult.Errors.Select(error => error.Description))}");
                }
            }
        }
    }
}
