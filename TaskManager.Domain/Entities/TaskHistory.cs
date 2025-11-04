namespace TaskManager.Domain.Entities;

public class TaskHistory
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public DateTime ModificationDate { get; set; }
    public string ChangeDescription { get; set; } = string.Empty;
    public string? FieldChanged { get; set; }
    public string? PreviousValue { get; set; }
    public string? NewValue { get; set; }
    
    public virtual Task Task { get; set; } = null!;
}