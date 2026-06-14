using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories;

public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<(IEnumerable<TaskItem> Tasks, int TotalCount)> GetTasksAsync(int pageNumber, int pageSize, string? title, string? status)
    {
        var query = _context.Tasks.Include(t => t.Project).Include(t => t.AssignedUser).AsQueryable();

        if (!string.IsNullOrEmpty(title))
        {
            query = query.Where(t => t.Title.Contains(title));
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }

        int totalCount = await query.CountAsync();
        
        var tasks = await query.Skip((pageNumber - 1) * pageSize)
                               .Take(pageSize)
                               .ToListAsync();

        return (tasks, totalCount);
    }
    
    public new async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tasks.Include(t => t.Project)
                                   .Include(t => t.AssignedUser)
                                   .Include(t => t.Comments)
                                   .FirstOrDefaultAsync(t => t.Id == id);
    }
}
