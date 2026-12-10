using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TodoApp.Data;
using TodoApp.Services;

namespace TodoApp.Tests;

// Accessor i thjeshtë pa AsyncLocal, që vlera të mbetet pas thirrjeve async në teste
public sealed class FakeUrlHelper : IUrlHelper
{
    public ActionContext ActionContext => throw new NotSupportedException();
    public string? Action(UrlActionContext actionContext) => null;
    public string? Content(string? contentPath) => contentPath;
    public bool IsLocalUrl(string? url) => url is not null && url.StartsWith('/') && !url.StartsWith("//");
    public string? RouteUrl(UrlRouteContext routeContext) => null;
    public string? Link(string? routeName, object? values) => null;
}

public sealed class SimpleHttpContextAccessor : IHttpContextAccessor
{
    public HttpContext? HttpContext { get; set; }
}

// Mjedis i vogël me SQLite në memorie dhe Identity të vërtetë (pa paketë mocking).
public sealed class TestHost : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:;Foreign Keys=False");
    public ServiceProvider Provider { get; }

    public TestHost(Dictionary<string, string?>? config = null)
    {
        _connection.Open();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection(config ?? []).Build());
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(_connection));
        services.AddAppIdentity();
        services.AddControllersWithViews();
        services.AddSingleton<IHttpContextAccessor, SimpleHttpContextAccessor>();
        Provider = services.BuildServiceProvider();
        Provider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
    }

    public T Get<T>() where T : notnull => Provider.GetRequiredService<T>();

    public static ClaimsPrincipal PrincipalFor(string? userId, bool admin = false)
    {
        var claims = new List<Claim>();
        if (userId is not null) claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));
        if (admin) claims.Add(new Claim(ClaimTypes.Role, TodoAuthorization.AdminRole));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, userId is null ? null : "test"));
    }

    public void Attach(Controller controller, ClaimsPrincipal? user = null)
    {
        var http = new DefaultHttpContext { RequestServices = Provider };
        if (user is not null) http.User = user;
        Provider.GetRequiredService<IHttpContextAccessor>().HttpContext = http;
        controller.ControllerContext = new ControllerContext { HttpContext = http };
        controller.Url = new FakeUrlHelper();
    }

    public void Dispose()
    {
        Provider.Dispose();
        _connection.Dispose();
    }
}
