using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoApp.Services;

// Kur token-i anti-forgery ka skaduar (p.sh. seanca mbaroi gjatë formës), përdoruesi çohet te hyrja në vend të 400.
public class AntiforgeryFailureFilter : IAlwaysRunResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is IAntiforgeryValidationFailedResult)
            context.Result = new RedirectToActionResult("Login", "Account", null);
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }
}
