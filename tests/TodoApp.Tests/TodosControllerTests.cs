using Microsoft.AspNetCore.Mvc;
using TodoApp.Controllers;
using TodoApp.Data;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Tests;

public class TodosControllerTests
{
    private static TodosController Create(TestHost host, string? userId, bool admin = false)
    {
        var c = new TodosController(host.Get<AppDbContext>(), host.Get<TodoAuthorization>());
        host.Attach(c, TestHost.PrincipalFor(userId, admin));
        return c;
    }

    private static async Task<int> AddTodo(TestHost host, string? ownerId)
    {
        var db = host.Get<AppDbContext>();
        var t = new TodoItem { Title = "T", OwnerId = ownerId };
        db.Todos.Add(t);
        await db.SaveChangesAsync();
        return t.Id;
    }

    [Fact]
    public async Task Create_StoresCurrentUserAsOwner()
    {
        using var host = new TestHost();
        var c = Create(host, "u1");

        // Pronari nuk merret kurrë nga forma, edhe nëse dërgohet
        await c.Create(new TodoItem { Title = "Test", OwnerId = "tjeter" });

        Assert.Equal("u1", host.Get<AppDbContext>().Todos.Single().OwnerId);
    }

    [Fact]
    public async Task Edit_OtherUsersRecord_IsForbidden()
    {
        using var host = new TestHost();
        var id = await AddTodo(host, "u1");
        var c = Create(host, "u2");

        Assert.IsType<ForbidResult>(await c.Edit(id));
        Assert.IsType<ForbidResult>(await c.Edit(id, new TodoItem { Title = "X" }));
        Assert.IsType<ForbidResult>(await c.Toggle(id));
        Assert.IsType<ForbidResult>(await c.Delete(id));
        Assert.IsType<ForbidResult>(await c.DeleteConfirmed(id));
        Assert.Equal("T", host.Get<AppDbContext>().Todos.Single().Title);
    }

    [Fact]
    public async Task Owner_CanEditToggleAndDeleteOwnRecord()
    {
        using var host = new TestHost();
        var id = await AddTodo(host, "u1");
        var c = Create(host, "u1");

        Assert.IsType<ViewResult>(await c.Delete(id));
        await c.Edit(id, new TodoItem { Title = "Ri" });
        await c.Toggle(id);
        var item = host.Get<AppDbContext>().Todos.Single();
        Assert.Equal("Ri", item.Title);
        Assert.True(item.IsDone);

        await c.DeleteConfirmed(id);
        Assert.Empty(host.Get<AppDbContext>().Todos);
    }

    [Fact]
    public async Task Admin_CanModifyOthersAndOwnerlessRecords()
    {
        using var host = new TestHost();
        var other = await AddTodo(host, "u1");
        var ownerless = await AddTodo(host, null);
        var c = Create(host, "admin", admin: true);

        Assert.IsType<RedirectToActionResult>(await c.Edit(other, new TodoItem { Title = "A" }));
        Assert.IsType<RedirectToActionResult>(await c.DeleteConfirmed(ownerless));
        Assert.Single(host.Get<AppDbContext>().Todos);
    }

    [Fact]
    public async Task OwnerlessRecord_IsForbiddenForRegularUser()
    {
        using var host = new TestHost();
        var id = await AddTodo(host, null);

        Assert.IsType<ForbidResult>(await Create(host, "u1").DeleteConfirmed(id));
    }

    [Fact]
    public async Task MissingRecord_ReturnsNotFound()
    {
        using var host = new TestHost();
        var c = Create(host, "u1");

        Assert.IsType<NotFoundResult>(await c.Edit(999));
        Assert.IsType<NotFoundResult>(await c.DeleteConfirmed(999));
    }

    [Fact]
    public async Task Index_ListsAllRecordsForAnyone()
    {
        using var host = new TestHost();
        await AddTodo(host, "u1");
        await AddTodo(host, "u2");

        var view = Assert.IsType<ViewResult>(await Create(host, null).Index());
        Assert.Equal(2, Assert.IsType<List<TodoItem>>(view.Model).Count);
    }
}
