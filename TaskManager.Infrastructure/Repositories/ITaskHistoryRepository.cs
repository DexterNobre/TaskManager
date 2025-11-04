using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Repositories;

public interface ITaskHistoryRepository
{
    System.Threading.Tasks.Task<TaskHistory> CreateAsync(TaskHistory history);
    System.Threading.Tasks.Task<IEnumerable<TaskHistory>> GetByTaskIdAsync(int taskId);
}