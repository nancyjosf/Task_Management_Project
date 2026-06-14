using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories;

public interface ITaskRepository : IRepository<TaskItem>
{
    Task<(IEnumerable<TaskItem> Tasks, int TotalCount)> GetTasksAsync(int pageNumber, int pageSize, string? title, string? status);
}
