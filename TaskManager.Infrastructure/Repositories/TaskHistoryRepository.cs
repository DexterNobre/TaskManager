using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class TaskHistoryRepository : ITaskHistoryRepository
{
    private readonly TaskManagerDbContext _context;

    public TaskHistoryRepository(TaskManagerDbContext context)
    {
        _context = context;
    }

    public async Task<TaskHistory> CreateAsync(TaskHistory history)
    {
        _context.TaskHistories.Add(history);
        await _context.SaveChangesAsync();
        return history;
    }

    public async Task<IEnumerable<TaskHistory>> GetByTaskIdAsync(int taskId)
    {
        return await _context.TaskHistories
            .Where(h => h.TaskId == taskId)
            .OrderByDescending(h => h.ModificationDate)
            .ToListAsync();
    }
}