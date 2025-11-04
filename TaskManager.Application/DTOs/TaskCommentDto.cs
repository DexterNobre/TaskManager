namespace TaskManager.Application.DTOs;

public class TaskCommentDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int AuthorUserId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}

public class CreateTaskCommentDto
{
    public string Text { get; set; } = string.Empty;
    public int AuthorUserId { get; set; }
}