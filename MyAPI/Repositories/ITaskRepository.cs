namespace Repositories;

using DTOs;
using Models;

public interface ITaskRepository
{
    Task<IReadOnlyList<UserTask>> GetAllTasksAsync();
    Task<UserTask?> GetTaskByIdAsync(int id);
    Task<UserTask> CreateTaskAsync(UserTask task);
    Task<UserTask?> ReplaceTaskAsync(int id, UserTask task);
    Task<UserTask?> PatchTaskAsync(int id, PatchTaskRequest patch);
    Task<bool> DeleteTaskAsync(int id);
}