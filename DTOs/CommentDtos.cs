namespace TaskManagementAPI.DTOs;

public class CommentCreateDto
{
    public string Text { get; set; } = string.Empty;
    public int TaskId { get; set; }
}

public class CommentResponseDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
}
