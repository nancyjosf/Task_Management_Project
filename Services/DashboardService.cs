using TaskManagementAPI.Repositories;

namespace TaskManagementAPI.Services;

public interface IDashboardService
{
    Task<object> GetDashboardStatsAsync();
}

public class DashboardService : IDashboardService
{
    private readonly IProjectRepository _projectRepo;
    private readonly ITaskRepository _taskRepo;
    private readonly IUserRepository _userRepo;

    public DashboardService(IProjectRepository projectRepo, ITaskRepository taskRepo, IUserRepository userRepo)
    {
        _projectRepo = projectRepo;
        _taskRepo = taskRepo;
        _userRepo = userRepo;
    }

    public async Task<object> GetDashboardStatsAsync()
    {
        var projects = await _projectRepo.GetAllAsync();
        var tasks = await _taskRepo.GetAllAsync();
        var users = await _userRepo.GetAllAsync();

        var stats = new
        {
            TotalProjects = projects.Count(),
            TotalTasks = tasks.Count(),
            TotalUsers = users.Count(),
            TasksByStatus = new
            {
                Pending = tasks.Count(t => t.Status == "Pending"),
                InProgress = tasks.Count(t => t.Status == "InProgress"),
                Completed = tasks.Count(t => t.Status == "Completed")
            }
        };

        return stats;
    }
}
