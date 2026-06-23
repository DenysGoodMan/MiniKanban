using System.ComponentModel.DataAnnotations;

namespace MiniKanban.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть ім'я виконавця")]
    [StringLength(80, ErrorMessage = "Ім'я має містити до 80 символів")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть email")]
    [EmailAddress(ErrorMessage = "Некоректний email")]
    [StringLength(120, ErrorMessage = "Email має містити до 120 символів")]
    public string Email { get; set; } = string.Empty;

    public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
}
