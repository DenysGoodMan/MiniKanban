using MiniKanban.Models;

namespace MiniKanban.Extensions;

public static class EnumDisplayExtensions
{
    public static string ToDisplayName(this KanbanTaskStatus status) => status switch
    {
        KanbanTaskStatus.ToDo => "To Do",
        KanbanTaskStatus.InProgress => "In Progress",
        KanbanTaskStatus.Done => "Done",
        _ => status.ToString()
    };

    public static string ToDisplayName(this TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "Low",
        TaskPriority.Medium => "Medium",
        TaskPriority.High => "High",
        _ => priority.ToString()
    };

    public static string ToUkrainianName(this KanbanTaskStatus status) => status switch
    {
        KanbanTaskStatus.ToDo => "Заплановано",
        KanbanTaskStatus.InProgress => "У роботі",
        KanbanTaskStatus.Done => "Виконано",
        _ => status.ToString()
    };

    public static string ToUkrainianName(this TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "Низький",
        TaskPriority.Medium => "Середній",
        TaskPriority.High => "Високий",
        _ => priority.ToString()
    };

    public static string ToCssClass(this TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "priority-low",
        TaskPriority.Medium => "priority-medium",
        TaskPriority.High => "priority-high",
        _ => "priority-medium"
    };
}
