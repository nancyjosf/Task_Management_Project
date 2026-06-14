using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;
using TaskManagementAPI.Middleware;

namespace TaskManagementAPI.Services;

public interface ICommentService
{
    Task<IEnumerable<CommentResponseDto>> GetCommentsByTaskIdAsync(int taskId);
    Task<CommentResponseDto> AddCommentAsync(int taskId, int userId, CommentCreateDto dto);
    Task DeleteCommentAsync(int commentId, int userId, string userRole);
}

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepo;
    private readonly ITaskRepository _taskRepo;

    public CommentService(ICommentRepository commentRepo, ITaskRepository taskRepo)
    {
        _commentRepo = commentRepo;
        _taskRepo = taskRepo;
    }

    public async Task<IEnumerable<CommentResponseDto>> GetCommentsByTaskIdAsync(int taskId)
    {
        var task = await _taskRepo.GetByIdAsync(taskId);
        if (task == null) throw new NotFoundException("Task not found");

        return task.Comments.Select(c => new CommentResponseDto
        {
            Id = c.Id,
            Text = c.Text,
            CreatedAt = c.CreatedAt,
            TaskId = c.TaskId,
            UserId = c.UserId,
            Username = c.User?.Username ?? "Unknown"
        });
    }

    public async Task<CommentResponseDto> AddCommentAsync(int taskId, int userId, CommentCreateDto dto)
    {
        var task = await _taskRepo.GetByIdAsync(taskId);
        if (task == null) throw new NotFoundException("Task not found");

        var comment = new Comment
        {
            Text = dto.Text,
            TaskId = taskId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _commentRepo.AddAsync(comment);
        await _commentRepo.SaveChangesAsync();

        return new CommentResponseDto
        {
            Id = comment.Id,
            Text = comment.Text,
            CreatedAt = comment.CreatedAt,
            TaskId = comment.TaskId,
            UserId = comment.UserId
        };
    }

    public async Task DeleteCommentAsync(int commentId, int userId, string userRole)
    {
        var comment = await _commentRepo.GetByIdAsync(commentId);
        if (comment == null) throw new NotFoundException("Comment not found");

        if (comment.UserId != userId && userRole != "Admin")
            throw new BadRequestException("You can only delete your own comments.");

        _commentRepo.Delete(comment);
        await _commentRepo.SaveChangesAsync();
    }
}
