namespace Repositories;

using DTOs;
using Models;

public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly object _gate = new();
    private readonly List<UserTask> _tasks = [];
    private int _nextId = 1;

    public Task<IReadOnlyList<UserTask>> GetAllTasksAsync()
    {
        lock (_gate)
        {
            IReadOnlyList<UserTask> tasks = _tasks.Select(task => Clone(task)).ToList();
            return Task.FromResult(tasks);
        }
    }

    public Task<UserTask?> GetTaskByIdAsync(int id)
    {
        lock (_gate)
        {
            var task = _tasks.Find(item => item.Id == id);
            return Task.FromResult(task is null ? null : Clone(task));
        }
    }

    public Task<UserTask> CreateTaskAsync(UserTask task)
    {
        lock (_gate)
        {
            var created = Clone(task, _nextId++);
            _tasks.Add(created);
            return Task.FromResult(Clone(created));
        }
    }

    public Task<UserTask?> ReplaceTaskAsync(int id, UserTask task)
    {
        lock (_gate)
        {
            var index = _tasks.FindIndex(item => item.Id == id);
            if (index < 0)
                return Task.FromResult<UserTask?>(null);

            var replacement = Clone(task, id);
            _tasks[index] = replacement;
            return Task.FromResult<UserTask?>(Clone(replacement));
        }
    }

    public Task<UserTask?> PatchTaskAsync(int id, PatchTaskRequest patch)
    {
        lock (_gate)
        {
            var task = _tasks.Find(item => item.Id == id);
            if (task is null)
                return Task.FromResult<UserTask?>(null);

            if (patch.Title is not null)
                task.Title = patch.Title;

            if (patch.Description is not null)
                task.Description = patch.Description;

            if (patch.IsComplete is { } isComplete)
                task.IsComplete = isComplete;

            if (patch.DueDate is { } dueDate)
                task.DueDate = dueDate.UtcDateTime;

            return Task.FromResult<UserTask?>(Clone(task));
        }
    }

    public Task<bool> DeleteTaskAsync(int id)
    {
        lock (_gate)
        {
            var index = _tasks.FindIndex(item => item.Id == id);
            if (index < 0)
                return Task.FromResult(false);

            _tasks.RemoveAt(index);
            return Task.FromResult(true);
        }
    }


    private static UserTask Clone(UserTask task)
    {
        return Clone(task, task.Id);
    }

    private static UserTask Clone(UserTask task, int id)
    {
        return new UserTask(task.Title, task.Description, task.DueDate)
        {
            Id = id,
            IsComplete = task.IsComplete
        };
    }
}
