using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TaskManagerDbContext _context;

    public TaskRepository(TaskManagerDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Domain.Entities.Task>> GetByProjectIdAsync(int projectId)
    {
        return await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .Include(t => t.Comments)
            .Include(t => t.History)
            .ToListAsync();
    }

    public async Task<Domain.Entities.Task?> GetByIdAsync(int id)
    {
        return await _context.Tasks
            .Include(t => t.Comments)
            .Include(t => t.History)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Domain.Entities.Task> CreateAsync(Domain.Entities.Task task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<Domain.Entities.Task> UpdateAsync(Domain.Entities.Task task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task != null)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> CountByProjectIdAsync(int projectId)
    {
        return await _context.Tasks.CountAsync(t => t.ProjectId == projectId);
    }

    public async Task<double> GetAverageCompletedTasksLast30DaysAsync()
    {
        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
        
        var completedTasks = await _context.TaskHistories
            .Where(h => h.ModificationDate >= thirtyDaysAgo && 
                       h.ChangeDescription.Contains("Status alterado") && 
                       h.NewValue == StatusTarefa.Concluida.ToString())
            .GroupBy(h => h.UserId)
            .Select(g => g.Count())
            .ToListAsync();

        return completedTasks.Any() ? completedTasks.Average() : 0;
    }
}