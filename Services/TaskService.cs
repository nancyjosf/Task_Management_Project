using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;
using TaskManagementAPI.Middleware;

namespace TaskManagementAPI.Services;

public interface ITaskService
{
    Task<PaginatedResultDto<TaskResponseDto>> GetTasksAsync(int pageNumber, int pageSize, string? title, string? status);
    Task<TaskResponseDto> GetByIdAsync(int id);
    Task<TaskResponseDto> CreateAsync(TaskCreateDto dto);
    Task UpdateAsync(int id, TaskUpdateDto dto);
    Task DeleteAsync(int id);
    Task AssignTaskAsync(int taskId, int userId);
    Task UpdateStatusAsync(int taskId, string status);
}

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepo;
    private readonly IProjectRepository _projectRepo;
    private readonly IUserRepository _userRepo;

    public TaskService(ITaskRepository taskRepo, IProjectRepository projectRepo, IUserRepository userRepo)
    {
        _taskRepo = taskRepo;
        _projectRepo = projectRepo;
        _userRepo = userRepo;
    }

    public async Task<PaginatedResultDto<TaskResponseDto>> GetTasksAsync(int pageNumber, int pageSize, string? title, string? status)
    {
        var (tasks, totalCount) = await _taskRepo.GetTasksAsync(pageNumber, pageSize, title, status);

        var dtos = tasks.Select(t => new TaskResponseDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            DueDate = t.DueDate,
            ProjectId = t.ProjectId,
            ProjectName = t.Project?.Name,
            AssignedUserId = t.AssignedUserId,
            AssignedUserName = t.AssignedUser?.Username
        });

        return new PaginatedResultDto<TaskResponseDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<TaskResponseDto> GetByIdAsync(int id)
    {
        var task = await _taskRepo.GetByIdAsync(id);
        if (task == null) throw new NotFoundException("Task not found");

        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            DueDate = task.DueDate,
            ProjectId = task.ProjectId,
            ProjectName = task.Project?.Name,
            AssignedUserId = task.AssignedUserId,
            AssignedUserName = task.AssignedUser?.Username
        };
    }

    public async Task<TaskResponseDto> CreateAsync(TaskCreateDto dto)
    {
        var project = await _projectRepo.GetByIdAsync(dto.ProjectId);
        if (project == null) throw new NotFoundException("Project not found");

        if (dto.AssignedUserId.HasValue)
        {
            var user = await _userRepo.GetByIdAsync(dto.AssignedUserId.Value);
            if (user == null) throw new NotFoundException("Assigned user not found");
        }

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            ProjectId = dto.ProjectId,
            AssignedUserId = dto.AssignedUserId,
            Status = "Pending"
        };

        await _taskRepo.AddAsync(task);
        await _taskRepo.SaveChangesAsync();

        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            DueDate = task.DueDate,
            ProjectId = task.ProjectId,
            AssignedUserId = task.AssignedUserId
        };
    }

    public async Task UpdateAsync(int id, TaskUpdateDto dto)
    {
        var task = await _taskRepo.GetByIdAsync(id);
        if (task == null) throw new NotFoundException("Task not found");

        if (dto.AssignedUserId.HasValue)
        {
            var user = await _userRepo.GetByIdAsync(dto.AssignedUserId.Value);
            if (user == null) throw new NotFoundException("Assigned user not found");
        }

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Status = dto.Status;
        task.DueDate = dto.DueDate;
        task.AssignedUserId = dto.AssignedUserId;

        _taskRepo.Update(task);
        await _taskRepo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _taskRepo.GetByIdAsync(id);
        if (task == null) throw new NotFoundException("Task not found");

        _taskRepo.Delete(task);
        await _taskRepo.SaveChangesAsync();
    }

    public async Task AssignTaskAsync(int taskId, int userId)
    {
        var task = await _taskRepo.GetByIdAsync(taskId);
        if (task == null) throw new NotFoundException("Task not found");

        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null) throw new NotFoundException("User not found");

        task.AssignedUserId = userId;
        _taskRepo.Update(task);
        await _taskRepo.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int taskId, string status)
    {
        var task = await _taskRepo.GetByIdAsync(taskId);
        if (task == null) throw new NotFoundException("Task not found");

        task.Status = status;
        _taskRepo.Update(task);
        await _taskRepo.SaveChangesAsync();
    }
}
