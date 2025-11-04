using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Repositories;

public interface ITaskCommentRepository
{
    System.Threading.Tasks.Task<TaskComment> CreateAsync(TaskComment comment);
    System.Threading.Tasks.Task<IEnumerable<TaskComment>> GetByTaskIdAsync(int taskId);
}