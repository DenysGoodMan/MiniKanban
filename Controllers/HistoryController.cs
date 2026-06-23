using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniKanban.Data;

namespace MiniKanban.Controllers;

public class HistoryController : Controller
{
    private readonly AppDbContext _context;

    public HistoryController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _context.TaskStatusHistories
            .AsNoTracking()
            .Include(x => x.TaskItem)
            .ThenInclude(x => x!.Board)
            .OrderByDescending(x => x.ChangedAt)
            .Take(200)
            .ToListAsync();

        return View(items);
    }
}
