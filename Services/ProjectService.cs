using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;
using TaskManagementAPI.Middleware;

namespace TaskManagementAPI.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponseDto>> GetAllAsync();
    Task<ProjectResponseDto> GetByIdAsync(int id);
    Task<ProjectResponseDto> CreateAsync(ProjectCreateDto dto);
    Task UpdateAsync(int id, ProjectUpdateDto dto);
    Task DeleteAsync(int id);
}

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepo;

    public ProjectService(IProjectRepository projectRepo)
    {
        _projectRepo = projectRepo;
    }

    public async Task<IEnumerable<ProjectResponseDto>> GetAllAsync()
    {
        var projects = await _projectRepo.GetAllAsync();
        return projects.Select(p => new ProjectResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description
        });
    }

    public async Task<ProjectResponseDto> GetByIdAsync(int id)
    {
        var project = await _projectRepo.GetByIdAsync(id);
        if (project == null) throw new NotFoundException("Project not found");

        return new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description
        };
    }

    public async Task<ProjectResponseDto> CreateAsync(ProjectCreateDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description
        };

        await _projectRepo.AddAsync(project);
        await _projectRepo.SaveChangesAsync();

        return new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description
        };
    }

    public async Task UpdateAsync(int id, ProjectUpdateDto dto)
    {
        var project = await _projectRepo.GetByIdAsync(id);
        if (project == null) throw new NotFoundException("Project not found");

        project.Name = dto.Name;
        project.Description = dto.Description;

        _projectRepo.Update(project);
        await _projectRepo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var project = await _projectRepo.GetByIdAsync(id);
        if (project == null) throw new NotFoundException("Project not found");

        _projectRepo.Delete(project);
        await _projectRepo.SaveChangesAsync();
    }
}
