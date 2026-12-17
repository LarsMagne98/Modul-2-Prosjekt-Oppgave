namespace DTOs;

public sealed record QueryDto
{
    public string? Title { get; init; }
    public bool? IsComplete { get; init; } = false;
    public DateTimeOffset? FromDate { get; init; }
    public DateTimeOffset? ToDate { get; init; }
}