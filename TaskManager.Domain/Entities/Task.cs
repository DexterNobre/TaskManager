using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class Task
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public StatusTarefa Status { get; set; }
    public PrioridadeTarefa Priority { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime LastUpdatedDate { get; set; }
    
    public virtual Project Project { get; set; } = null!;
    public virtual ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
    public virtual ICollection<TaskHistory> History { get; set; } = new List<TaskHistory>();
}