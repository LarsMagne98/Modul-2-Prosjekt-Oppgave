using DTOs;
using Models;
using Repositories;
using Scalar.AspNetCore;
using Validation;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/", () => Results.Ok(new
{
    name = "Task API",
    description = "Et enkelt API for oppgaver.",
    endpoints = new[] { "/tasks", "/tasks/{id}" }
}));

app.MapGet("/tasks", async (HttpRequest request, ITaskRepository repository) =>
{
    var query = new QueryDto();
    var errors = new List<string>();

    if (request.Query.TryGetValue("title", out var title))
        query = query with { Title = title.ToString().Trim() };

    if (request.Query.TryGetValue("isComplete", out var status))
    {
        if (bool.TryParse(status.ToString(), out var completed))
            query = query with { IsComplete = completed };
        else
            errors.Add("isComplete må være true eller false.");
    }

    errors.AddRange(TaskValidator.ValidateQuery(query));
    if (errors.Count > 0)
        return Error(400, "Ugyldig filterverdi.", errors);

    var tasks = await repository.GetAllTasksAsync();
    var result = tasks
        .Where(task => query.Title is null ||
            task.Title.Contains(query.Title, StringComparison.OrdinalIgnoreCase))
        .Where(task => query.IsComplete is null ||
            task.IsComplete == query.IsComplete)
        .ToList();

    return Results.Ok(result);
});

app.MapGet("/tasks/{id:int}", async (int id, ITaskRepository repository) =>
{
    var task = await repository.GetTaskByIdAsync(id);
    return task is null ? ErrorForId(404, "Oppgaven ble ikke funnet.", id) : Results.Ok(task);
});

app.MapPost("/tasks", async (CreateTaskRequest request, ITaskRepository repository) =>
{
    var errors = TaskValidator.ValidateCreate(request);
    if (errors.Count > 0)
        return Error(400, "Ugyldig oppgave.", errors);

    var task = await repository.CreateTaskAsync(CreateTask(request));
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapPut("/tasks/{id:int}", async (
    int id,
    UpdateTaskRequest request,
    ITaskRepository repository) =>
{
    var errors = TaskValidator.ValidateUpdate(request);
    if (errors.Count > 0)
        return Error(400, "Ugyldig oppgave.", errors);

    var task = await repository.ReplaceTaskAsync(id, UpdateTask(request));
    return task is null ? ErrorForId(404, "Oppgaven ble ikke funnet.", id) : Results.Ok(task);
});

app.MapPatch("/tasks/{id:int}", async (
    int id,
    PatchTaskRequest request,
    ITaskRepository repository) =>
{
    var errors = TaskValidator.ValidatePatch(request);
    if (errors.Count > 0)
        return Error(400, "Ugyldig oppgave.", errors);

    var task = await repository.PatchTaskAsync(id, TaskValidator.NormalizePatch(request));
    return task is null ? ErrorForId(404, "Oppgaven ble ikke funnet.", id) : Results.Ok(task);
});

app.MapDelete("/tasks/{id:int}", async (int id, ITaskRepository repository) =>
{
    var deleted = await repository.DeleteTaskAsync(id);
    return deleted ? Results.NoContent() : ErrorForId(404, "Oppgaven ble ikke funnet.", id);
});

app.Run();

static UserTask CreateTask(CreateTaskRequest request)
{
    var normalized = TaskValidator.NormalizeCreate(request);
    return new UserTask(normalized.Title, normalized.Description, normalized.DueDate.UtcDateTime)
    {
        IsComplete = normalized.IsComplete
    };
}

static UserTask UpdateTask(UpdateTaskRequest request)
{
    var normalized = TaskValidator.NormalizeUpdate(request);
    return new UserTask(normalized.Title, normalized.Description, normalized.DueDate.UtcDateTime)
    {
        IsComplete = normalized.IsComplete
    };
}

static IResult Error(int statusCode, string error, IEnumerable<string> details)
{
    return Results.Json(new { error, details = details.ToArray() }, statusCode: statusCode);
}

static IResult ErrorForId(int statusCode, string error, int id)
{
    return Error(statusCode, error, [$"Fant ingen oppgave med id {id}."]);
}
