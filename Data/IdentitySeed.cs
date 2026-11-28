using IdentityAssignment.Models;
using Microsoft.AspNetCore.Identity;

namespace IdentityAssignment.Data;

public static class IdentitySeed
{
    private static readonly string[] Roles = ["Admin", "Student"];

    public static async Task SeedRolesAndAdminAsync(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger logger)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles)
        {
            if (await roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new IdentityRole(role));
            EnsureSucceeded(result, $"Could not create the {role} role");
        }

        var email = configuration["AdminBootstrap:Email"];
        var password = configuration["AdminBootstrap:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation(
                "Admin bootstrap is not configured. Set AdminBootstrap__Email and AdminBootstrap__Password to provision an administrator.");
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Both AdminBootstrap:Email and AdminBootstrap:Password must be configured together.");
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = configuration["AdminBootstrap:FirstName"] ?? "Site",
                LastName = configuration["AdminBootstrap:LastName"] ?? "Administrator"
            };
            var createResult = await userManager.CreateAsync(admin, password);
            EnsureSucceeded(createResult, "Could not create the bootstrap administrator");
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            EnsureSucceeded(roleResult, "Could not assign the Admin role");
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"{message}: {errors}");
        }
    }
}
