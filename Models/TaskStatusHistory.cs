namespace MiniKanban.Models;

public class TaskStatusHistory
{
    public int Id { get; set; }

    public int TaskItemId { get; set; }
    public TaskItem? TaskItem { get; set; }

    public KanbanTaskStatus OldStatus { get; set; }
    public KanbanTaskStatus NewStatus { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
