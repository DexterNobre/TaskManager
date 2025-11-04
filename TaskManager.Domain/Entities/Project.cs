namespace TaskManager.Domain.Entities;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; }
    public int OwnerUserId { get; set; }
    
    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}