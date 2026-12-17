using DTOs;

namespace Validation;

public static class TaskValidator
{
    public static IReadOnlyList<string> ValidateCreate(CreateTaskRequest request)
    {
        var errors = new List<string>();
        ValidateText(request.Title, "Title", 100, errors);
        ValidateText(request.Description, "Description", 1000, errors);
        ValidateDueDate(request.DueDate, errors);
        return errors;
    }

    public static IReadOnlyList<string> ValidateUpdate(UpdateTaskRequest request)
    {
        var errors = new List<string>();
        ValidateText(request.Title, "Title", 100, errors);
        ValidateText(request.Description, "Description", 1000, errors);
        ValidateDueDate(request.DueDate, errors);
        return errors;
    }

    public static IReadOnlyList<string> ValidatePatch(PatchTaskRequest request)
    {
        var errors = new List<string>();
        ValidateOptionalText(request.Title, "Title", 100, errors);
        ValidateOptionalText(request.Description, "Description", 1000, errors);
        if (request.DueDate is { } dueDate)
            ValidateDueDate(dueDate, errors);

        var fieldCount =
            (request.Title is null ? 0 : 1) +
            (request.Description is null ? 0 : 1) +
            (request.IsComplete is null ? 0 : 1) +
            (request.DueDate is null ? 0 : 1);

        if (fieldCount is 0)
            errors.Add("PATCH må inneholde minst ett felt.");
        else if (fieldCount > 2)
            errors.Add("PATCH kan oppdatere høyst to felt.");

        return errors;
    }

    public static IReadOnlyList<string> ValidateQuery(QueryDto query)
    {
        var errors = new List<string>();
        if (query.Title is not null)
            ValidateOptionalText(query.Title, "Title-filteret", 100, errors);
        return errors;
    }

    public static CreateTaskRequest NormalizeCreate(CreateTaskRequest request)
    {
        return request with
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim()
        };
    }

    public static UpdateTaskRequest NormalizeUpdate(UpdateTaskRequest request)
    {
        return request with
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim()
        };
    }

    public static PatchTaskRequest NormalizePatch(PatchTaskRequest request)
    {
        return request with
        {
            Title = request.Title?.Trim(),
            Description = request.Description?.Trim()
        };
    }

    private static void ValidateText(
        string value,
        string field,
        int maxLength,
        List<string> errors)
    {
        var text = value.Trim();
        if (text.Length is 0)
            errors.Add($"{field} kan ikke være tomt.");
        else if (text.Length > maxLength)
            errors.Add($"{field} kan ikke være lengre enn {maxLength} tegn.");
    }

    private static void ValidateOptionalText(
        string? value,
        string field,
        int maxLength,
        List<string> errors)
    {
        if (value is not null)
            ValidateText(value, field, maxLength, errors);
    }

    private static void ValidateDueDate(DateTimeOffset dueDate, List<string> errors)
    {
        if (dueDate == default)
            errors.Add("DueDate må være en gyldig dato og tid.");
    }
}
