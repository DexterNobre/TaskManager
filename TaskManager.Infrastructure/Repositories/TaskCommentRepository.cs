using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class TaskCommentRepository : ITaskCommentRepository
{
    private readonly TaskManagerDbContext _context;

    public TaskCommentRepository(TaskManagerDbContext context)
    {
        _context = context;
    }

    public async Task<TaskComment> CreateAsync(TaskComment comment)
    {
        _context.TaskComments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<IEnumerable<TaskComment>> GetByTaskIdAsync(int taskId)
    {
        return await _context.TaskComments
            .Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedDate)
            .ToListAsync();
    }
}