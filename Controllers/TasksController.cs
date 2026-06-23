using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniKanban.Data;
using MiniKanban.Models;
using MiniKanban.Extensions;
using MiniKanban.ViewModels;

namespace MiniKanban.Controllers;

public class TasksController : Controller
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int boardId, string title, string? description, TaskPriority priority, DateTime? deadline, int? assigneeId)
    {
        var boardExists = await _context.Boards.AnyAsync(x => x.Id == boardId);
        if (!boardExists)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Назва завдання обов'язкова.";
            return RedirectToAction("Details", "Boards", new { id = boardId });
        }

        var task = new TaskItem
        {
            BoardId = boardId,
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Priority = priority,
            Deadline = deadline,
            AssigneeId = assigneeId,
            Status = KanbanTaskStatus.ToDo,
            CreatedAt = DateTime.UtcNow
        };

        _context.TaskItems.Add(task);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Завдання додано.";
        return RedirectToAction("Details", "Boards", new { id = boardId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var task = await _context.TaskItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (task is null)
        {
            return NotFound();
        }

        await FillSelectListsAsync();

        var model = new TaskEditViewModel
        {
            Id = task.Id,
            BoardId = task.BoardId,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            Deadline = task.Deadline,
            AssigneeId = task.AssigneeId
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TaskEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillSelectListsAsync();
            return View(model);
        }

        var task = await _context.TaskItems.FindAsync(model.Id);
        if (task is null)
        {
            return NotFound();
        }

        var oldStatus = task.Status;

        task.Title = model.Title.Trim();
        task.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        task.Priority = model.Priority;
        task.Deadline = model.Deadline;
        task.AssigneeId = model.AssigneeId;
        task.Status = model.Status;

        ApplyDoneDate(task, oldStatus, model.Status);
        AddHistoryIfStatusChanged(task.Id, oldStatus, model.Status);

        await _context.SaveChangesAsync();
        TempData["Success"] = "Завдання оновлено.";
        return RedirectToAction("Details", "Boards", new { id = task.BoardId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _context.TaskItems.FindAsync(id);
        if (task is null)
        {
            return NotFound();
        }

        var boardId = task.BoardId;
        _context.TaskItems.Remove(task);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Завдання видалено.";
        return RedirectToAction("Details", "Boards", new { id = boardId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, KanbanTaskStatus status)
    {
        var task = await _context.TaskItems.FindAsync(id);
        if (task is null)
        {
            return NotFound();
        }

        var oldStatus = task.Status;
        task.Status = status;
        ApplyDoneDate(task, oldStatus, status);
        AddHistoryIfStatusChanged(task.Id, oldStatus, status);

        await _context.SaveChangesAsync();
        TempData["Success"] = "Статус завдання змінено.";
        return RedirectToAction("Details", "Boards", new { id = task.BoardId });
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> UpdateStatus([FromBody] StatusUpdateRequest request)
    {
        var task = await _context.TaskItems.FindAsync(request.TaskId);
        if (task is null)
        {
            return NotFound(new { message = "Завдання не знайдено" });
        }

        var oldStatus = task.Status;
        task.Status = request.Status;
        ApplyDoneDate(task, oldStatus, request.Status);
        AddHistoryIfStatusChanged(task.Id, oldStatus, request.Status);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            task.Id,
            status = task.Status.ToString(),
            doneAt = task.DoneAt?.ToString("yyyy-MM-dd HH:mm"),
            message = request.Status == KanbanTaskStatus.Done
                ? "Завдання перенесено в Done. Дату виконання зафіксовано."
                : $"Завдання перенесено в колонку {request.Status.ToDisplayName()}."
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int taskItemId, string authorName, string text)
    {
        var task = await _context.TaskItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == taskItemId);
        if (task is null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(authorName) || string.IsNullOrWhiteSpace(text))
        {
            TempData["Error"] = "Для коментаря потрібно вказати автора і текст.";
            return RedirectToAction("Details", "Boards", new { id = task.BoardId });
        }

        _context.Comments.Add(new Comment
        {
            TaskItemId = taskItemId,
            AuthorName = authorName.Trim(),
            Text = text.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        TempData["Success"] = "Коментар додано.";
        return RedirectToAction("Details", "Boards", new { id = task.BoardId });
    }

    private async Task FillSelectListsAsync()
    {
        ViewBag.Users = await _context.AppUsers.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    private static void ApplyDoneDate(TaskItem task, KanbanTaskStatus oldStatus, KanbanTaskStatus newStatus)
    {
        if (oldStatus != KanbanTaskStatus.Done && newStatus == KanbanTaskStatus.Done)
        {
            task.DoneAt = DateTime.UtcNow;
        }
        else if (newStatus != KanbanTaskStatus.Done)
        {
            task.DoneAt = null;
        }
    }

    private void AddHistoryIfStatusChanged(int taskId, KanbanTaskStatus oldStatus, KanbanTaskStatus newStatus)
    {
        if (oldStatus == newStatus)
        {
            return;
        }

        _context.TaskStatusHistories.Add(new TaskStatusHistory
        {
            TaskItemId = taskId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedAt = DateTime.UtcNow
        });
    }
}
