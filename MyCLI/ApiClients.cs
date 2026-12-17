using System.Diagnostics;
using System.Net.Http.Json;
using Models;

namespace MyCLI;

public sealed class ApiClient(HttpClient http)
{
    public async Task<IReadOnlyList<UserTask>> GetTasksAsync(
        string? title = null,
        bool? isComplete = null)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(title))
            query.Add($"title={Uri.EscapeDataString(title.Trim())}");
        if (isComplete is { } status)
            query.Add($"isComplete={status.ToString().ToLowerInvariant()}");

        var path = "/tasks";
        if (query.Count > 0)
            path += "?" + string.Join("&", query);

        using var response = await http.GetAsync(path);
        return await ReadAsync<UserTask[]>(response);
    }

    public async Task<UserTask> GetTaskAsync(int id)
    {
        using var response = await http.GetAsync($"/tasks/{id}");
        return await ReadAsync<UserTask>(response);
    }

    public async Task<UserTask> CreateTaskAsync(TaskInput input)
    {
        using var response = await http.PostAsJsonAsync("/tasks", input);
        return await ReadAsync<UserTask>(response);
    }

    public async Task<UserTask> ReplaceTaskAsync(int id, TaskInput input)
    {
        using var response = await http.PutAsJsonAsync($"/tasks/{id}", input);
        return await ReadAsync<UserTask>(response);
    }

    public async Task<UserTask> PatchStatusAsync(int id, bool isComplete)
    {
        using var response = await http.PatchAsJsonAsync(
            $"/tasks/{id}",
            new { isComplete });
        return await ReadAsync<UserTask>(response);
    }

    public async Task DeleteTaskAsync(int id)
    {
        using var response = await http.DeleteAsync($"/tasks/{id}");
        if (response.IsSuccessStatusCode)
            return;

        await ThrowApiErrorAsync(response);
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            var value = await response.Content.ReadFromJsonAsync<T>();
            return value ?? throw new ApiClientException("API returnerte et tomt svar.");
        }

        await ThrowApiErrorAsync(response);
        throw new UnreachableException();
    }

    private static async Task ThrowApiErrorAsync(HttpResponseMessage response)
    {
        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        if (error is null)
            throw new ApiClientException(
                $"API returnerte HTTP {(int)response.StatusCode}.");

        var message = error.Error;
        if (error.Details.Length > 0)
            message += "\n- " + string.Join("\n- ", error.Details);

        throw new ApiClientException(message);
    }
}

public sealed record ApiError(string Error, string[] Details);

public sealed class ApiClientException(string message) : Exception(message);
