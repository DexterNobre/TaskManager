using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async System.Threading.Tasks.Task<IEnumerable<ProjectDto>> GetProjectsByOwnerAsync(int ownerUserId)
    {
        var projects = await _projectRepository.GetByOwnerUserIdAsync(ownerUserId);
        return projects.Select(p => new ProjectDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedDate = p.CreatedDate,
            OwnerUserId = p.OwnerUserId,
            TaskCount = p.Tasks.Count
        });
    }

    public async System.Threading.Tasks.Task<ProjectDto?> GetProjectByIdAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null) return null;

        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedDate = project.CreatedDate,
            OwnerUserId = project.OwnerUserId,
            TaskCount = project.Tasks.Count
        };
    }

    public async System.Threading.Tasks.Task<ProjectDto> CreateProjectAsync(CreateProjectDto createProjectDto)
    {
        var project = new Project
        {
            Name = createProjectDto.Name,
            Description = createProjectDto.Description,
            OwnerUserId = createProjectDto.OwnerUserId,
            CreatedDate = DateTime.UtcNow
        };

        var createdProject = await _projectRepository.CreateAsync(project);
        
        return new ProjectDto
        {
            Id = createdProject.Id,
            Name = createdProject.Name,
            Description = createdProject.Description,
            CreatedDate = createdProject.CreatedDate,
            OwnerUserId = createdProject.OwnerUserId,
            TaskCount = 0
        };
    }

    public async System.Threading.Tasks.Task DeleteProjectAsync(int id)
    {
        var hasPendingTasks = await _projectRepository.HasPendingOrInProgressTasksAsync(id);
        if (hasPendingTasks)
        {
            throw new InvalidOperationException("Não é possível remover um projeto com tarefas pendentes ou em andamento. Conclua ou remova as tarefas primeiro.");
        }

        await _projectRepository.DeleteAsync(id);
    }
}