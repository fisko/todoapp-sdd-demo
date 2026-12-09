using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Tests;

public class IdentityConfigurationTests
{
    [Fact]
    public void IdentityOptions_FollowSpec()
    {
        using var host = new TestHost();
        var o = host.Get<IOptions<IdentityOptions>>().Value;

        Assert.Equal(5, o.Lockout.MaxFailedAccessAttempts);
        Assert.Equal(TimeSpan.FromMinutes(5), o.Lockout.DefaultLockoutTimeSpan);
        Assert.Equal(8, o.Password.RequiredLength);
        Assert.False(o.Password.RequireDigit);
        Assert.False(o.Password.RequireUppercase);
        Assert.False(o.Password.RequireNonAlphanumeric);
        Assert.True(o.User.RequireUniqueEmail);
    }

    [Fact]
    public void Cookie_ExpiresAfter8HoursSliding()
    {
        using var host = new TestHost();
        var o = host.Get<IOptionsMonitor<CookieAuthenticationOptions>>().Get(IdentityConstants.ApplicationScheme);

        Assert.Equal(TimeSpan.FromHours(8), o.ExpireTimeSpan);
        Assert.True(o.SlidingExpiration);
        Assert.Equal("/Account/AccessDenied", o.AccessDeniedPath.Value);
        Assert.Equal("/Account/Login", o.LoginPath.Value);
    }

    [Fact]
    public async Task ErrorMessages_AreInAlbanian()
    {
        using var host = new TestHost();
        var users = host.Get<UserManager<ApplicationUser>>();

        var short1 = await users.CreateAsync(new ApplicationUser { UserName = "a@b.al", Email = "a@b.al" }, "short");
        Assert.Contains(short1.Errors, e => e.Description.Contains("të paktën 8"));

        await users.CreateAsync(new ApplicationUser { UserName = "a@b.al", Email = "a@b.al" }, "longenough");
        var dup = await users.CreateAsync(new ApplicationUser { UserName = "x", Email = "a@b.al" }, "longenough");
        Assert.Contains(dup.Errors, e => e.Description.Contains("regjistruar"));
    }
}
