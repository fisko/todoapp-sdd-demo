using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Controllers;

[Authorize]
public class TodosController(AppDbContext db, TodoAuthorization auth) : Controller
{
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private bool CanModify(TodoItem item) =>
        auth.CanModify(item.OwnerId, CurrentUserId, User.IsInRole(TodoAuthorization.AdminRole));

    // GET /Todos : lista publike; ato që nuk janë kryer shfaqen të parat
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var items = await db.Todos
            .OrderBy(t => t.IsDone)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(items);
    }

    // GET /Todos/Create : forma e zbrazët
    public IActionResult Create() => View();

    // POST /Todos/Create : ruan detyrën e re me pronarin; Bind kufizon fushat nga forma
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Notes")] TodoItem item)
    {
        if (!ModelState.IsValid) return View(item);

        item.OwnerId = CurrentUserId;
        db.Todos.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET /Todos/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return NotFound();
        return CanModify(item) ? View(item) : Forbid();
    }

    // POST /Todos/Edit/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Title,Notes")] TodoItem input)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return NotFound();
        if (!CanModify(item)) return Forbid();
        if (!ModelState.IsValid) return View(item);

        item.Title = input.Title;
        item.Notes = input.Notes;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST /Todos/Toggle/5 : e shënon si të kryer / të pakryer
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return NotFound();
        if (!CanModify(item)) return Forbid();

        item.IsDone = !item.IsDone;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET /Todos/Delete/5 : faqe konfirmimi
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return NotFound();
        return CanModify(item) ? View(item) : Forbid();
    }

    // POST /Todos/Delete/5 : fshirje e përhershme
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return NotFound();
        if (!CanModify(item)) return Forbid();

        db.Todos.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
