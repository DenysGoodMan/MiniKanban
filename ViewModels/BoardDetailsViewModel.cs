using MiniKanban.Models;

namespace MiniKanban.ViewModels;

public class BoardDetailsViewModel
{
    public Board Board { get; set; } = new();
    public List<TaskItem> Tasks { get; set; } = new();
    public List<AppUser> Users { get; set; } = new();
    public int? SelectedAssigneeId { get; set; }
    public TaskPriority? SelectedPriority { get; set; }
    public BoardStatistics Statistics { get; set; } = new();
}

public class BoardStatistics
{
    public int ToDoCount { get; set; }
    public int InProgressCount { get; set; }
    public int DoneCount { get; set; }
    public int CompletedLastWeek { get; set; }
}
