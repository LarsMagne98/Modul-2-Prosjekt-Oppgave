using DTOs;

namespace Validation;

/// <summary>Validerer og normaliserer API-inndata for oppgaver og filtre.</summary>
public static class TaskValidator
{
    public static string TrimText(string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    public static IReadOnlyList<string> ValidateCreate(CreateTaskRequest request)
    {
        return ValidateTextFields(request.Title, request.Description);
    }

    public static IReadOnlyList<string> ValidateUpdate(UpdateTaskRequest request)
    {
        return ValidateTextFields(request.Title, request.Description);
    }

    public static IReadOnlyList<string> ValidatePatch(PatchTaskRequest request)
    {
        var errors = new List<string>();

        if (request.Title is not null)
        {
            var title = TrimText(request.Title);
            if (title.Length is 0)
                errors.Add("Title kan ikke være tomt.");
            else if (title.Length > 100)
                errors.Add("Title kan ikke være lengre enn 100 tegn.");
        }

        if (request.Description is not null)
        {
            var description = TrimText(request.Description);
            if (description.Length is 0)
                errors.Add("Description kan ikke være tomt.");
            else if (description.Length > 1000)
                errors.Add("Description kan ikke være lengre enn 1000 tegn.");
        }

        if (request.DueDate is { } dueDate && dueDate == default)
            errors.Add("DueDate må være en gyldig dato og tid.");

        if (errors.Count is 0)
            return Array.Empty<string>();

        return errors;
    }

    public static IReadOnlyList<string> ValidateQuery(QueryDto query)
    {
        var errors = new List<string>();

        if (query.Title is not null)
        {
            var title = TrimText(query.Title);
            if (title.Length > 100)
                errors.Add("Title-filteret kan ikke være lengre enn 100 tegn.");
        }

        if (query.FromDate is { } fromDate && fromDate == default)
            errors.Add("FromDate må være en gyldig dato.");

        if (query.ToDate is { } toDate && toDate == default)
            errors.Add("ToDate må være en gyldig dato.");

        if (query.FromDate is { } from && query.ToDate is { } to && from > to)
            errors.Add("FromDate kan ikke være senere enn ToDate.");

        return errors.Count is 0 ? Array.Empty<string>() : errors;
    }

    public static CreateTaskRequest NormalizeCreate(CreateTaskRequest request)
    {
        return request with
        {
            Title = TrimText(request.Title),
            Description = TrimText(request.Description)
        };
    }

    public static UpdateTaskRequest NormalizeUpdate(UpdateTaskRequest request)
    {
        return request with
        {
            Title = TrimText(request.Title),
            Description = TrimText(request.Description)
        };
    }

    public static PatchTaskRequest NormalizePatch(PatchTaskRequest request)
    {
        return request with
        {
            Title = request.Title is null ? null : TrimText(request.Title),
            Description = request.Description is null ? null : TrimText(request.Description)
        };
    }

    private static IReadOnlyList<string> ValidateTextFields(string title, string description)
    {
        var errors = new List<string>();

        var normalizedTitle = TrimText(title);
        if (normalizedTitle.Length is 0)
            errors.Add("Title kan ikke være tomt.");
        else if (normalizedTitle.Length > 100)
            errors.Add("Title kan ikke være lengre enn 100 tegn.");

        var normalizedDescription = TrimText(description);
        if (normalizedDescription.Length is 0)
            errors.Add("Description kan ikke være tomt.");
        else if (normalizedDescription.Length > 1000)
            errors.Add("Description kan ikke være lengre enn 1000 tegn.");

        return errors.Count is 0 ? Array.Empty<string>() : errors;
    }
}
