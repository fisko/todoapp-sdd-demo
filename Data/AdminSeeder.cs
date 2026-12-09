using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Data;

public static class AdminSeeder
{
    // Krijon rolet dhe administratorin fillestar nga konfigurimi (user-secrets / App Settings).
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var config = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("AdminSeeder");

        foreach (var role in new[] { TodoAuthorization.AdminRole, TodoAuthorization.UserRole })
        {
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));
        }

        var email = config["InitialAdmin:Email"];
        var password = config["InitialAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("InitialAdmin:Email/Password nuk janë vendosur; nuk u krijua administrator.");
            return;
        }

        var existing = await users.FindByEmailAsync(email);
        if (existing is not null)
        {
            if (!await users.IsInRoleAsync(existing, TodoAuthorization.AdminRole))
                logger.LogWarning("Përdoruesi {Email} ekziston por nuk është administrator; nuk u ndryshua.", email);
            return;
        }

        var admin = new ApplicationUser { UserName = email, Email = email };
        var created = await users.CreateAsync(admin, password);
        if (!created.Succeeded)
        {
            logger.LogError("Administratori nuk u krijua: {Errors}",
                string.Join("; ", created.Errors.Select(e => e.Description)));
            return;
        }
        await users.AddToRoleAsync(admin, TodoAuthorization.AdminRole);
    }
}
