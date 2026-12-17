namespace Models;

public sealed record UserTask(
    int Id,
    string Title,
    string Description,
    bool IsComplete,
    DateTimeOffset DueDate);

public sealed record TaskInput(
    string Title,
    string Description,
    bool IsComplete,
    DateTimeOffset DueDate);
