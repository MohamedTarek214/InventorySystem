using Microsoft.AspNetCore.Identity;
using ProductInventory.DAL.Entities;

namespace ProductInventory.PL.Data;

public static class IdentitySeed
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    /// <summary>
    /// Creates the "Admin" and "User" roles, then creates (or promotes) the admin account
    /// described by the "SeedAdmin" configuration section:
    ///   SeedAdmin:Email, SeedAdmin:FullName, SeedAdmin:Password
    /// The password is NOT stored in appsettings.json. Set it with user-secrets (see README).
    /// </summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentitySeed));

        foreach (var role in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                ThrowIfFailed(result, $"creating role '{role}'");
            }
        }

        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        var fullName = configuration["SeedAdmin:FullName"];

        if (string.IsNullOrWhiteSpace(email))
        {
            logger.LogWarning("SeedAdmin:Email is not configured. No admin account was seeded.");
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "SeedAdmin:Password is not configured, so the admin '{Email}' was not created. " +
                    "Set it with: dotnet user-secrets set \"SeedAdmin:Password\" \"<password>\"", email);
                return;
            }

            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = string.IsNullOrWhiteSpace(fullName) ? "Administrator" : fullName.Trim()
            };

            var created = await userManager.CreateAsync(admin, password);
            ThrowIfFailed(created, "creating the admin account");
        }

        // Also covers an existing account that registered normally and should become the admin.
        if (!await userManager.IsInRoleAsync(admin, AdminRole))
        {
            var added = await userManager.AddToRoleAsync(admin, AdminRole);
            ThrowIfFailed(added, "adding the admin to the Admin role");
        }
    }

    private static void ThrowIfFailed(IdentityResult result, string action)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Identity seed failed while {action}: " +
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}
