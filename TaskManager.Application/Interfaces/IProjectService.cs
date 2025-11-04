using TaskManager.Application.DTOs;

namespace TaskManager.Application.Interfaces;

public interface IProjectService
{
    System.Threading.Tasks.Task<IEnumerable<ProjectDto>> GetProjectsByOwnerAsync(int ownerUserId);
    System.Threading.Tasks.Task<ProjectDto?> GetProjectByIdAsync(int id);
    System.Threading.Tasks.Task<ProjectDto> CreateProjectAsync(CreateProjectDto createProjectDto);
    System.Threading.Tasks.Task DeleteProjectAsync(int id);
}