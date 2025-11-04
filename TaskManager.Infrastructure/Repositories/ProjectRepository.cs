using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly TaskManagerDbContext _context;

    public ProjectRepository(TaskManagerDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<IEnumerable<Project>> GetByOwnerUserIdAsync(int ownerUserId)
    {
        return await _context.Projects
            .Where(p => p.OwnerUserId == ownerUserId)
            .Include(p => p.Tasks)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<Project?> GetByIdAsync(int id)
    {
        return await _context.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async System.Threading.Tasks.Task<Project> CreateAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async System.Threading.Tasks.Task<Project> UpdateAsync(Project project)
    {
        _context.Projects.Update(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async System.Threading.Tasks.Task DeleteAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project != null)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }
    }

    public async System.Threading.Tasks.Task<bool> HasPendingOrInProgressTasksAsync(int projectId)
    {
        return await _context.Tasks
            .AnyAsync(t => t.ProjectId == projectId && 
                          (t.Status == StatusTarefa.Pendente || t.Status == StatusTarefa.EmAndamento));
    }
}