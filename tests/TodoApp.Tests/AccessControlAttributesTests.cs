using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using TodoApp.Controllers;
using TodoApp.Services;

namespace TodoApp.Tests;

public class AccessControlAttributesTests
{
    private static IEnumerable<MethodInfo> Actions(Type t) =>
        t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
         .Where(m => typeof(IActionResult).IsAssignableFrom(m.ReturnType)
                  || typeof(Task<IActionResult>).IsAssignableFrom(m.ReturnType));

    [Fact]
    public void TodosController_RequiresLogin_ExceptIndex()
    {
        Assert.NotNull(typeof(TodosController).GetCustomAttribute<AuthorizeAttribute>());

        var anonymous = Actions(typeof(TodosController))
            .Where(m => m.GetCustomAttribute<AllowAnonymousAttribute>() is not null)
            .Select(m => m.Name)
            .ToList();
        Assert.Equal([nameof(TodosController.Index)], anonymous);
    }

    [Theory]
    [InlineData(typeof(TodosController))]
    [InlineData(typeof(AccountController))]
    public void EveryPostAction_ValidatesAntiForgeryToken(Type controller)
    {
        var posts = Actions(controller).Where(m => m.GetCustomAttribute<HttpPostAttribute>() is not null).ToList();

        Assert.NotEmpty(posts);
        Assert.All(posts, m => Assert.NotNull(m.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>()));
    }

    private sealed class FailedAntiforgery : IActionResult, IAntiforgeryValidationFailedResult
    {
        public Task ExecuteResultAsync(ActionContext context) => Task.CompletedTask;
    }

    [Fact]
    public void AntiforgeryFailure_RedirectsToLogin()
    {
        var ctx = new ActionContext(new Microsoft.AspNetCore.Http.DefaultHttpContext(), new RouteData(), new ActionDescriptor());
        var executing = new ResultExecutingContext(ctx, [], new FailedAntiforgery(), new object());

        new AntiforgeryFailureFilter().OnResultExecuting(executing);

        var redirect = Assert.IsType<RedirectToActionResult>(executing.Result);
        Assert.Equal("Login", redirect.ActionName);
        Assert.Equal("Account", redirect.ControllerName);
    }

    [Fact]
    public void OtherResults_AreLeftUntouched()
    {
        var ctx = new ActionContext(new Microsoft.AspNetCore.Http.DefaultHttpContext(), new RouteData(), new ActionDescriptor());
        var original = new OkResult();
        var executing = new ResultExecutingContext(ctx, [], original, new object());

        new AntiforgeryFailureFilter().OnResultExecuting(executing);

        Assert.Same(original, executing.Result);
    }
}
