using System.ComponentModel.DataAnnotations;

namespace MiniKanban.Models;

public class TaskItem
{
    public int Id { get; set; }

    public int BoardId { get; set; }
    public Board? Board { get; set; }

    [Required(ErrorMessage = "Вкажіть назву завдання")]
    [StringLength(120, ErrorMessage = "Назва завдання має містити до 120 символів")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1200, ErrorMessage = "Опис має містити до 1200 символів")]
    public string? Description { get; set; }

    public KanbanTaskStatus Status { get; set; } = KanbanTaskStatus.ToDo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? Deadline { get; set; }

    public int? AssigneeId { get; set; }
    public AppUser? Assignee { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DoneAt { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<TaskStatusHistory> StatusHistory { get; set; } = new List<TaskStatusHistory>();
}
