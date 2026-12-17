using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DTOs;

public sealed record CreateTaskRequest
{
    [Required]
    public required string Title { get; init; }

    [Required]
    public required string Description { get; init; }

    [DefaultValue(false)]
    public bool IsComplete { get; init; } = false;

    [Required]
    public required DateTimeOffset DueDate { get; init; }
}

public sealed record UpdateTaskRequest
{
    [Required]
    public required string Title { get; init; }

    [Required]
    public required string Description { get; init; }

    public bool IsComplete { get; init; }

    [Required]
    public required DateTimeOffset DueDate { get; init; }
}

public sealed record PatchTaskRequest
{
    public string? Title { get; init; }

    public string? Description { get; init; }

    public bool? IsComplete { get; init; }

    public DateTimeOffset? DueDate { get; init; }
}
