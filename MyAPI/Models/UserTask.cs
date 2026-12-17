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
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public bool IsComplete { get; set; }

    public DateTime DueDate { get; set; } = DateTime.UtcNow.Date;

}