using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;

namespace TodoApp.Controllers;

public class HomeController : Controller
{
    // Faqja e gabimit (përdoret nga UseExceptionHandler në Program.cs)
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Faqe në shqip për kodet e statusit pa trup (p.sh. 404); përdoret nga UseStatusCodePagesWithReExecute
    [Route("Home/Status")]
    public IActionResult Status(int code)
    {
        ViewData["Code"] = code;
        return View();
    }
}
