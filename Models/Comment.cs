using System.ComponentModel.DataAnnotations;

namespace MiniKanban.Models;

public class Comment
{
    public int Id { get; set; }

    public int TaskItemId { get; set; }
    public TaskItem? TaskItem { get; set; }

    [Required(ErrorMessage = "Вкажіть автора")]
    [StringLength(80, ErrorMessage = "Ім'я автора має містити до 80 символів")]
    public string AuthorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Коментар не може бути порожнім")]
    [StringLength(800, ErrorMessage = "Коментар має містити до 800 символів")]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
