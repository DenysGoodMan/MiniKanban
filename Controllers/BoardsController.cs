using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniKanban.Data;
using MiniKanban.Models;
using MiniKanban.ViewModels;

namespace MiniKanban.Controllers;

public class BoardsController : Controller
{
    private readonly AppDbContext _context;

    public BoardsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var boards = await _context.Boards
            .Include(x => x.Tasks)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(boards);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Board board)
    {
        if (!ModelState.IsValid)
        {
            var boards = await _context.Boards.Include(x => x.Tasks).ToListAsync();
            return View("Index", boards);
        }

        _context.Boards.Add(board);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Дошку створено.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var board = await _context.Boards.FindAsync(id);
        if (board is null)
        {
            return NotFound();
        }

        return View(board);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Board board)
    {
        if (id != board.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(board);
        }

        _context.Update(board);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Дошку оновлено.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var board = await _context.Boards.FindAsync(id);
        if (board is null)
        {
            return NotFound();
        }

        _context.Boards.Remove(board);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Дошку видалено разом із її завданнями.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, int? assigneeId, TaskPriority? priority)
    {
        var board = await _context.Boards.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (board is null)
        {
            return NotFound();
        }

        IQueryable<TaskItem> taskQuery = _context.TaskItems
            .AsNoTracking()
            .Where(x => x.BoardId == id)
            .Include(x => x.Assignee)
            .Include(x => x.Comments.OrderByDescending(c => c.CreatedAt));

        if (assigneeId.HasValue)
        {
            taskQuery = taskQuery.Where(x => x.AssigneeId == assigneeId.Value);
        }

        if (priority.HasValue)
        {
            taskQuery = taskQuery.Where(x => x.Priority == priority.Value);
        }

        var tasks = await taskQuery
            .OrderByDescending(x => x.Priority)
            .ThenBy(x => x.Deadline ?? DateTime.MaxValue)
            .ThenBy(x => x.CreatedAt)
            .ToListAsync();

        var allBoardTasks = _context.TaskItems.AsNoTracking().Where(x => x.BoardId == id);
        var weekAgo = DateTime.UtcNow.AddDays(-7);

        var statistics = new BoardStatistics
        {
            ToDoCount = await allBoardTasks.CountAsync(x => x.Status == KanbanTaskStatus.ToDo),
            InProgressCount = await allBoardTasks.CountAsync(x => x.Status == KanbanTaskStatus.InProgress),
            DoneCount = await allBoardTasks.CountAsync(x => x.Status == KanbanTaskStatus.Done),
            CompletedLastWeek = await allBoardTasks.CountAsync(x => x.DoneAt != null && x.DoneAt >= weekAgo)
        };

        var users = await _context.AppUsers.AsNoTracking().OrderBy(x => x.Name).ToListAsync();

        var model = new BoardDetailsViewModel
        {
            Board = board,
            Tasks = tasks,
            Users = users,
            SelectedAssigneeId = assigneeId,
            SelectedPriority = priority,
            Statistics = statistics
        };

        return View(model);
    }

    public IActionResult Error()
    {
        return View("Error");
    }
}
