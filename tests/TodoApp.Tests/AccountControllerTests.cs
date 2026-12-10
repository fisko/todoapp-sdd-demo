using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.Controllers;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Tests;

public class AccountControllerTests
{
    private static async Task<AccountController> CreateAsync(TestHost host)
    {
        var roles = host.Get<RoleManager<IdentityRole>>();
        await roles.CreateAsync(new IdentityRole(TodoAuthorization.UserRole));
        var c = new AccountController(host.Get<UserManager<ApplicationUser>>(), host.Get<SignInManager<ApplicationUser>>());
        host.Attach(c);
        return c;
    }

    private static RegisterViewModel Reg(string email, string pw = "password1") =>
        new() { Email = email, Password = pw, ConfirmPassword = pw };

    [Fact]
    public async Task Register_CreatesUserWithUserRole()
    {
        using var host = new TestHost();
        var c = await CreateAsync(host);

        var result = await c.Register(Reg("a@b.al"));

        Assert.IsType<RedirectToActionResult>(result);
        var users = host.Get<UserManager<ApplicationUser>>();
        var user = await users.FindByEmailAsync("a@b.al");
        Assert.NotNull(user);
        Assert.True(await users.IsInRoleAsync(user!, TodoAuthorization.UserRole));
        Assert.False(await users.IsInRoleAsync(user!, TodoAuthorization.AdminRole));
    }

    [Fact]
    public async Task Register_DuplicateEmail_IsRejectedWithAlbanianMessage()
    {
        using var host = new TestHost();
        var c = await CreateAsync(host);
        await c.Register(Reg("a@b.al"));

        var result = await c.Register(Reg("a@b.al"));

        Assert.IsType<ViewResult>(result);
        Assert.Contains(c.ModelState[""]!.Errors, e => e.ErrorMessage.Contains("regjistruar"));
    }

    [Fact]
    public async Task Login_WrongCredentials_GivesGenericMessage()
    {
        using var host = new TestHost();
        var c = await CreateAsync(host);
        await c.Register(Reg("a@b.al"));

        var wrongPw = await c.Login(new LoginViewModel { Email = "a@b.al", Password = "gabim-gabim" });
        var noUser = await c.Login(new LoginViewModel { Email = "nuk@ka.al", Password = "gabim-gabim" });

        Assert.IsType<ViewResult>(wrongPw);
        Assert.IsType<ViewResult>(noUser);
        var msgs = c.ModelState[""]!.Errors.Select(e => e.ErrorMessage).Distinct().ToList();
        Assert.Single(msgs);
    }

    [Fact]
    public async Task Login_ExternalReturnUrl_IsIgnored()
    {
        using var host = new TestHost();
        var c = await CreateAsync(host);
        await c.Register(Reg("a@b.al"));

        var ext = await c.Login(new LoginViewModel { Email = "a@b.al", Password = "password1" }, "https://evil.example");
        var local = await c.Login(new LoginViewModel { Email = "a@b.al", Password = "password1" }, "/Todos/Create");

        Assert.IsType<RedirectToActionResult>(ext);
        Assert.Equal("/Todos/Create", Assert.IsType<RedirectResult>(local).Url);
    }

    [Fact]
    public async Task Login_Locks_After5FailedAttempts()
    {
        using var host = new TestHost();
        var c = await CreateAsync(host);
        await c.Register(Reg("a@b.al"));

        for (var i = 0; i < 5; i++)
            await c.Login(new LoginViewModel { Email = "a@b.al", Password = "gabim-gabim" });

        // Edhe fjalëkalimi i saktë refuzohet gjatë bllokimit
        var result = await c.Login(new LoginViewModel { Email = "a@b.al", Password = "password1" });
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Logout_ClearsAuthCookieAndRedirectsToList()
    {
        using var host = new TestHost();
        var c = await CreateAsync(host);
        await c.Register(Reg("a@b.al"));

        var result = await c.Logout();

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Todos", redirect.ControllerName);
        // Cookie e hyrjes fshihet (vlerë bosh, data e skaduar)
        var setCookie = c.Response.Headers.SetCookie.ToString();
        Assert.Contains("expires=Thu, 01 Jan 1970", setCookie);
    }

    [Fact]
    public async Task AccessDenied_Returns403()
    {
        using var host = new TestHost();
        var c = await CreateAsync(host);

        c.AccessDenied();

        Assert.Equal(403, c.Response.StatusCode);
    }
}
