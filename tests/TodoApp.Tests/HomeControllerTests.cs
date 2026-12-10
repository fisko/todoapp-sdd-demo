using Microsoft.AspNetCore.Mvc;
using TodoApp.Controllers;

namespace TodoApp.Tests;

public class HomeControllerTests
{
    [Theory]
    [InlineData(404)]
    [InlineData(500)]
    public void Status_PassesCodeToView(int code)
    {
        var result = new HomeController().Status(code);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(code, view.ViewData["Code"]);
    }
}
