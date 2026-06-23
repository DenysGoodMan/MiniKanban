using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniKanban.Data;
using MiniKanban.Models;

namespace MiniKanban.Controllers;

public class UsersController : Controller
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.AppUsers
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(users);
    }

    public IActionResult Create()
    {
        return View(new AppUser());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppUser user)
    {
        if (!ModelState.IsValid)
        {
            return View(user);
        }

        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Виконавця додано.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await _context.AppUsers.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AppUser user)
    {
        if (id != user.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(user);
        }

        _context.AppUsers.Update(user);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Виконавця оновлено.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.AppUsers.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        _context.AppUsers.Remove(user);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Виконавця видалено. Призначені завдання залишилися без виконавця.";
        return RedirectToAction(nameof(Index));
    }
}
