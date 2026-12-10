using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.Controllers;
using TodoApp.Data;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Tests;

public class AdminSeederTests
{
    private static Dictionary<string, string?> Cfg(string? email, string? pw) => new()
    {
        ["InitialAdmin:Email"] = email,
        ["InitialAdmin:Password"] = pw
    };

    [Fact]
    public async Task WithConfig_CreatesAdminAndRoles()
    {
        using var host = new TestHost(Cfg("admin@test.al", "adminpass1"));

        await AdminSeeder.SeedAsync(host.Provider);

        var users = host.Get<UserManager<ApplicationUser>>();
        var admin = await users.FindByEmailAsync("admin@test.al");
        Assert.NotNull(admin);
        Assert.True(await users.IsInRoleAsync(admin!, TodoAuthorization.AdminRole));
        var roles = host.Get<RoleManager<IdentityRole>>();
        Assert.True(await roles.RoleExistsAsync(TodoAuthorization.UserRole));
    }

    [Fact]
    public async Task WithoutConfig_CreatesNoAdmin()
    {
        using var host = new TestHost(Cfg(null, null));

        await AdminSeeder.SeedAsync(host.Provider);

        Assert.Empty(host.Get<UserManager<ApplicationUser>>().Users);
    }

    [Fact]
    public async Task RunningTwice_DoesNotDuplicate()
    {
        using var host = new TestHost(Cfg("admin@test.al", "adminpass1"));

        await AdminSeeder.SeedAsync(host.Provider);
        await AdminSeeder.SeedAsync(host.Provider);

        Assert.Single(host.Get<UserManager<ApplicationUser>>().Users);
    }

    [Fact]
    public async Task ExistingRegularUser_WithAdminEmail_IsNotPromoted()
    {
        using var host = new TestHost(Cfg("admin@test.al", "adminpass1"));
        var users = host.Get<UserManager<ApplicationUser>>();
        await users.CreateAsync(new ApplicationUser { UserName = "admin@test.al", Email = "admin@test.al" }, "userpass12");

        await AdminSeeder.SeedAsync(host.Provider);

        var user = (await users.FindByEmailAsync("admin@test.al"))!;
        Assert.False(await users.IsInRoleAsync(user, TodoAuthorization.AdminRole));
        Assert.True(await users.CheckPasswordAsync(user, "userpass12"));
    }

    [Fact]
    public async Task PublicRegistration_NeverGivesAdminRole()
    {
        using var host = new TestHost(Cfg("admin@test.al", "adminpass1"));
        await AdminSeeder.SeedAsync(host.Provider);
        var c = new AccountController(host.Get<UserManager<ApplicationUser>>(), host.Get<SignInManager<ApplicationUser>>());
        host.Attach(c);

        await c.Register(new RegisterViewModel { Email = "u@test.al", Password = "password1", ConfirmPassword = "password1" });

        var users = host.Get<UserManager<ApplicationUser>>();
        Assert.False(await users.IsInRoleAsync((await users.FindByEmailAsync("u@test.al"))!, TodoAuthorization.AdminRole));
    }
}
