using Microsoft.EntityFrameworkCore;
using MiniKanban.Models;

namespace MiniKanban.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Boards.AnyAsync() || await db.AppUsers.AnyAsync())
        {
            return;
        }

        var users = new List<AppUser>
        {
            new() { Name = "Олена Петренко", Email = "olena.petrenko@example.com" },
            new() { Name = "Іван Коваль", Email = "ivan.koval@example.com" },
            new() { Name = "Марія Шевченко", Email = "maria.shevchenko@example.com" }
        };

        var board = new Board
        {
            Name = "Навчальний mini-Kanban",
            Description = "Демонстраційна дошка із завданнями, фільтрами, коментарями та статистикою."
        };

        db.AppUsers.AddRange(users);
        db.Boards.Add(board);
        await db.SaveChangesAsync();

        var now = DateTime.UtcNow;
        var tasks = new List<TaskItem>
        {
            new()
            {
                BoardId = board.Id,
                Title = "Спроєктувати модель даних",
                Description = "Описати сутності Board, AppUser, TaskItem, Comment та зв'язки між ними.",
                Status = KanbanTaskStatus.Done,
                Priority = TaskPriority.High,
                AssigneeId = users[0].Id,
                CreatedAt = now.AddDays(-8),
                Deadline = now.AddDays(-5),
                DoneAt = now.AddDays(-2)
            },
            new()
            {
                BoardId = board.Id,
                Title = "Створити CRUD для дощок",
                Description = "Додати створення, перегляд, редагування та видалення дошок.",
                Status = KanbanTaskStatus.InProgress,
                Priority = TaskPriority.Medium,
                AssigneeId = users[1].Id,
                CreatedAt = now.AddDays(-5),
                Deadline = now.AddDays(2)
            },
            new()
            {
                BoardId = board.Id,
                Title = "Реалізувати drag&drop",
                Description = "Перетягування карток між колонками To Do, In Progress та Done.",
                Status = KanbanTaskStatus.ToDo,
                Priority = TaskPriority.High,
                AssigneeId = users[2].Id,
                CreatedAt = now.AddDays(-3),
                Deadline = now.AddDays(1)
            },
            new()
            {
                BoardId = board.Id,
                Title = "Додати коментарі до завдань",
                Description = "Форма автора і тексту коментаря без перезавантаження сторінки не обов'язкова, достатньо POST-форми.",
                Status = KanbanTaskStatus.ToDo,
                Priority = TaskPriority.Medium,
                AssigneeId = users[0].Id,
                CreatedAt = now.AddDays(-2),
                Deadline = now.AddDays(4)
            },
            new()
            {
                BoardId = board.Id,
                Title = "Налаштувати фільтри",
                Description = "Фільтр за виконавцем та пріоритетом, підсвітка протермінованих завдань.",
                Status = KanbanTaskStatus.InProgress,
                Priority = TaskPriority.Low,
                AssigneeId = users[1].Id,
                CreatedAt = now.AddDays(-4),
                Deadline = now.AddDays(-1)
            },
            new()
            {
                BoardId = board.Id,
                Title = "Підготувати README зі скріншотами",
                Description = "Описати стек, запуск, структуру проєкту та критерії виконання.",
                Status = KanbanTaskStatus.ToDo,
                Priority = TaskPriority.Low,
                AssigneeId = users[2].Id,
                CreatedAt = now.AddDays(-1),
                Deadline = now.AddDays(7)
            }
        };

        db.TaskItems.AddRange(tasks);
        await db.SaveChangesAsync();

        db.Comments.AddRange(
            new Comment
            {
                TaskItemId = tasks[0].Id,
                AuthorName = "Олена",
                Text = "Модель даних готова, можна переходити до контролерів.",
                CreatedAt = now.AddDays(-2)
            },
            new Comment
            {
                TaskItemId = tasks[2].Id,
                AuthorName = "Марія",
                Text = "Drag&drop буде реалізовано через HTML5 Drag and Drop API.",
                CreatedAt = now.AddHours(-10)
            }
        );

        db.TaskStatusHistories.AddRange(
            new TaskStatusHistory
            {
                TaskItemId = tasks[0].Id,
                OldStatus = KanbanTaskStatus.ToDo,
                NewStatus = KanbanTaskStatus.InProgress,
                ChangedAt = now.AddDays(-7)
            },
            new TaskStatusHistory
            {
                TaskItemId = tasks[0].Id,
                OldStatus = KanbanTaskStatus.InProgress,
                NewStatus = KanbanTaskStatus.Done,
                ChangedAt = now.AddDays(-2)
            }
        );

        await db.SaveChangesAsync();
    }
}
