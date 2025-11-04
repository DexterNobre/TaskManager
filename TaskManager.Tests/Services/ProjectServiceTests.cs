using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Tests.Services;

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _mockProjectRepository;
    private readonly ProjectService _projectService;

    public ProjectServiceTests()
    {
        _mockProjectRepository = new Mock<IProjectRepository>();
        _projectService = new ProjectService(_mockProjectRepository.Object);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteProjectAsync_WithPendingTasks_ShouldThrowInvalidOperationException()
    {
        var projectId = 1;
        _mockProjectRepository.Setup(x => x.HasPendingOrInProgressTasksAsync(projectId))
            .ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _projectService.DeleteProjectAsync(projectId));
        
        Assert.Contains("Não é possível remover um projeto com tarefas pendentes ou em andamento", exception.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteProjectAsync_WithoutPendingTasks_ShouldDeleteSuccessfully()
    {
        var projectId = 1;
        _mockProjectRepository.Setup(x => x.HasPendingOrInProgressTasksAsync(projectId))
            .ReturnsAsync(false);

        await _projectService.DeleteProjectAsync(projectId);

        _mockProjectRepository.Verify(x => x.DeleteAsync(projectId), Times.Once);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateProjectAsync_ShouldCreateProjectWithCorrectData()
    {
        var createDto = new CreateProjectDto
        {
            Name = "Test Project",
            Description = "Test Description",
            OwnerUserId = 1
        };

        var createdProject = new Project
        {
            Id = 1,
            Name = createDto.Name,
            Description = createDto.Description,
            OwnerUserId = createDto.OwnerUserId,
            CreatedDate = DateTime.UtcNow
        };

        _mockProjectRepository.Setup(x => x.CreateAsync(It.IsAny<Project>()))
            .ReturnsAsync(createdProject);

        var result = await _projectService.CreateProjectAsync(createDto);

        Assert.Equal(createdProject.Id, result.Id);
        Assert.Equal(createdProject.Name, result.Name);
        Assert.Equal(createdProject.Description, result.Description);
        Assert.Equal(createdProject.OwnerUserId, result.OwnerUserId);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetProjectsByOwnerAsync_ShouldReturnMappedProjects()
    {
        var ownerId = 1;
        var projects = new List<Project>
        {
            new Project
            {
                Id = 1,
                Name = "Project 1",
                OwnerUserId = ownerId,
                CreatedDate = DateTime.UtcNow,
                Tasks = new List<Domain.Entities.Task>()
            }
        };
        
        _mockProjectRepository.Setup(x => x.GetByOwnerUserIdAsync(ownerId))
            .ReturnsAsync(projects);

        var result = await _projectService.GetProjectsByOwnerAsync(ownerId);
        var resultList = result.ToList();

        Assert.Single(resultList);
        Assert.Equal("Project 1", resultList[0].Name);
        Assert.Equal(0, resultList[0].TaskCount);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetProjectByIdAsync_WithNonExistentProject_ShouldReturnNull()
    {
        var projectId = 999;
        _mockProjectRepository.Setup(x => x.GetByIdAsync(projectId))
            .ReturnsAsync((Project)null);

        var result = await _projectService.GetProjectByIdAsync(projectId);

        Assert.Null(result);
    }
}