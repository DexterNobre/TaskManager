using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Repositories;

public interface IProjectRepository
{
    System.Threading.Tasks.Task<IEnumerable<Project>> GetByOwnerUserIdAsync(int ownerUserId);
    System.Threading.Tasks.Task<Project?> GetByIdAsync(int id);
    System.Threading.Tasks.Task<Project> CreateAsync(Project project);
    System.Threading.Tasks.Task<Project> UpdateAsync(Project project);
    System.Threading.Tasks.Task DeleteAsync(int id);
    System.Threading.Tasks.Task<bool> HasPendingOrInProgressTasksAsync(int projectId);
}