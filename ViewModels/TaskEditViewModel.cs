using System.ComponentModel.DataAnnotations;
using MiniKanban.Models;

namespace MiniKanban.ViewModels;

public class TaskEditViewModel
{
    public int Id { get; set; }
    public int BoardId { get; set; }

    [Required(ErrorMessage = "Вкажіть назву завдання")]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1200)]
    public string? Description { get; set; }

    public KanbanTaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? Deadline { get; set; }
    public int? AssigneeId { get; set; }
}
