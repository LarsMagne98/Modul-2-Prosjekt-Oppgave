using System.ComponentModel.DataAnnotations;

namespace Models;

public class UserTask(string title, string description, DateTime dueDate)
{
    [Key]
    public int Id { get; init; }
    public string Title { get; set; } = title;
    public string Description { get; set; } = description;
    public bool IsComplete { get; set; }
    public DateTime DueDate { get; set; } = dueDate;
}