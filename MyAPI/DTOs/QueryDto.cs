namespace DTOs;

public sealed record QueryDto
{
    public string? Title { get; init; }
    public bool? IsComplete { get; init; }
    public DateTimeOffset? FromDate { get; init; }
    public DateTimeOffset? ToDate { get; init; }
}