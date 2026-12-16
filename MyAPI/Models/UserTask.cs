using System.ComponentModel.DataAnnotations;

namespace Models;

public class UserTask
{
    public UserTask(string title, string description, DateTime dueDate)
    {
        Title = title;
        Description = description;
        DueDate = dueDate;
    }

    [Key]
    public int Id { get; init; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string Description { get; set; } = string.Empty;

    public bool IsComplete { get; set; }

    public DateTime DueDate { get; set; } = DateTime.UtcNow.Date;
}