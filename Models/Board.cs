using System.ComponentModel.DataAnnotations;

namespace MiniKanban.Models;

public class Board
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву дошки")]
    [StringLength(80, ErrorMessage = "Назва дошки має містити до 80 символів")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Опис має містити до 500 символів")]
    public string? Description { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
