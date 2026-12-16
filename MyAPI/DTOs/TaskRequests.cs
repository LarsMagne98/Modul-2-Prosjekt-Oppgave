using System.ComponentModel.DataAnnotations;

namespace DTOs;

public sealed record CreateTaskRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public required string Title { get; init; }

    [Required, StringLength(1000, MinimumLength = 1)]
    public required string Description { get; init; }

    public bool IsComplete { get; init; }

    [Required]
    public required DateTimeOffset DueDate { get; init; }
}

public sealed record UpdateTaskRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public required string Title { get; init; }

    [Required, StringLength(1000, MinimumLength = 1)]
    public required string Description { get; init; }

    public bool IsComplete { get; init; }

    [Required]
    public required DateTimeOffset DueDate { get; init; }
}

public sealed record PatchTaskRequest
{
    [StringLength(100, MinimumLength = 1)]
    public string? Title { get; init; }

    [StringLength(1000, MinimumLength = 1)]
    public string? Description { get; init; }

    public bool? IsComplete { get; init; }

    public DateTimeOffset? DueDate { get; init; }
}
