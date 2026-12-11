using System.Security.Claims;
using Domain.Constants;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new AppUser
            {
                FullName = "Administrator",
                UserName = configuration["SeedAdmin:UserName"] ?? "admin",
                Email = email,
                EmailConfirmed = true
            };

            var create = await userManager.CreateAsync(admin, password);
            if (!create.Succeeded)
                return;
        }

        if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
            await userManager.AddToRoleAsync(admin, AppRoles.Admin);

        var claims = await userManager.GetClaimsAsync(admin);
        if (!claims.Any(c => c.Type == AppClaimTypes.Department && c.Value == AppClaimValues.Registry))
            await userManager.AddClaimAsync(admin, new Claim(AppClaimTypes.Department, AppClaimValues.Registry));
    }
}
