using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Infrastructure.Repositories;

public interface ITaskRepository
{
    System.Threading.Tasks.Task<IEnumerable<Domain.Entities.Task>> GetByProjectIdAsync(int projectId);
    System.Threading.Tasks.Task<Domain.Entities.Task?> GetByIdAsync(int id);
    System.Threading.Tasks.Task<Domain.Entities.Task> CreateAsync(Domain.Entities.Task task);
    System.Threading.Tasks.Task<Domain.Entities.Task> UpdateAsync(Domain.Entities.Task task);
    System.Threading.Tasks.Task DeleteAsync(int id);
    System.Threading.Tasks.Task<int> CountByProjectIdAsync(int projectId);
    System.Threading.Tasks.Task<double> GetAverageCompletedTasksLast30DaysAsync();
}