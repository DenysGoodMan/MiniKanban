using MiniKanban.Models;

namespace MiniKanban.ViewModels;

public class StatusUpdateRequest
{
    public int TaskId { get; set; }
    public KanbanTaskStatus Status { get; set; }
}
