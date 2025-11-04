using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _mockTaskRepository;
    private readonly Mock<ITaskCommentRepository> _mockCommentRepository;
    private readonly Mock<ITaskHistoryRepository> _mockHistoryRepository;
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _mockTaskRepository = new Mock<ITaskRepository>();
        _mockCommentRepository = new Mock<ITaskCommentRepository>();
        _mockHistoryRepository = new Mock<ITaskHistoryRepository>();
        _taskService = new TaskService(_mockTaskRepository.Object, _mockCommentRepository.Object, _mockHistoryRepository.Object);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateTaskAsync_WhenProjectHas20Tasks_ShouldThrowInvalidOperationException()
    {
        var projectId = 1;
        var createTaskDto = new CreateTaskDto
        {
            Title = "Test Task",
            Priority = PrioridadeTarefa.Media
        };

        _mockTaskRepository.Setup(x => x.CountByProjectIdAsync(projectId))
            .ReturnsAsync(20);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _taskService.CreateTaskAsync(projectId, createTaskDto));
        
        Assert.Contains("Um projeto pode ter no máximo 20 tarefas", exception.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateTaskAsync_WhenProjectHasLessThan20Tasks_ShouldCreateTask()
    {
        var projectId = 1;
        var createTaskDto = new CreateTaskDto
        {
            Title = "Test Task",
            Description = "Test Description",
            Priority = PrioridadeTarefa.Alta
        };

        var createdTask = new Domain.Entities.Task
        {
            Id = 1,
            ProjectId = projectId,
            Title = createTaskDto.Title,
            Description = createTaskDto.Description,
            Priority = createTaskDto.Priority,
            Status = StatusTarefa.Pendente,
            CreatedDate = DateTime.UtcNow,
            LastUpdatedDate = DateTime.UtcNow
        };

        _mockTaskRepository.Setup(x => x.CountByProjectIdAsync(projectId))
            .ReturnsAsync(5);
        _mockTaskRepository.Setup(x => x.CreateAsync(It.IsAny<Domain.Entities.Task>()))
            .ReturnsAsync(createdTask);

        var result = await _taskService.CreateTaskAsync(projectId, createTaskDto);

        Assert.Equal(createdTask.Id, result.Id);
        Assert.Equal(createdTask.Title, result.Title);
        Assert.Equal(createdTask.Priority, result.Priority);
        Assert.Equal(StatusTarefa.Pendente, result.Status);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateTaskAsync_ShouldCreateHistoryRecord()
    {
        var taskId = 1;
        var userId = 1;
        var existingTask = new Domain.Entities.Task
        {
            Id = taskId,
            Title = "Old Title",
            Status = StatusTarefa.Pendente,
            Priority = PrioridadeTarefa.Media,
            CreatedDate = DateTime.UtcNow,
            LastUpdatedDate = DateTime.UtcNow
        };

        var updateDto = new UpdateTaskDto
        {
            Title = "New Title",
            Status = StatusTarefa.EmAndamento
        };

        _mockTaskRepository.Setup(x => x.GetByIdAsync(taskId))
            .ReturnsAsync(existingTask);
        _mockTaskRepository.Setup(x => x.UpdateAsync(It.IsAny<Domain.Entities.Task>()))
            .ReturnsAsync(existingTask);

        await _taskService.UpdateTaskAsync(taskId, updateDto, userId);

        _mockHistoryRepository.Verify(x => x.CreateAsync(It.Is<TaskHistory>(h => 
            h.TaskId == taskId && 
            h.UserId == userId && 
            h.ChangeDescription == "Título alterado")), Times.Once);
        
        _mockHistoryRepository.Verify(x => x.CreateAsync(It.Is<TaskHistory>(h => 
            h.TaskId == taskId && 
            h.UserId == userId && 
            h.ChangeDescription.Contains("Status alterado"))), Times.Once);
    }

    [Fact]
    public async System.Threading.Tasks.Task AddCommentAsync_ShouldCreateCommentAndHistoryRecord()
    {
        var taskId = 1;
        var createCommentDto = new CreateTaskCommentDto
        {
            Text = "Test comment",
            AuthorUserId = 1
        };

        var createdComment = new TaskComment
        {
            Id = 1,
            TaskId = taskId,
            AuthorUserId = createCommentDto.AuthorUserId,
            Text = createCommentDto.Text,
            CreatedDate = DateTime.UtcNow
        };

        _mockCommentRepository.Setup(x => x.CreateAsync(It.IsAny<TaskComment>()))
            .ReturnsAsync(createdComment);

        var result = await _taskService.AddCommentAsync(taskId, createCommentDto);

        Assert.Equal(createdComment.Id, result.Id);
        Assert.Equal(createdComment.Text, result.Text);
        
        _mockHistoryRepository.Verify(x => x.CreateAsync(It.Is<TaskHistory>(h => 
            h.TaskId == taskId && 
            h.UserId == createCommentDto.AuthorUserId && 
            h.ChangeDescription.Contains("Comentário adicionado"))), Times.Once);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateTaskAsync_WithNonExistentTask_ShouldThrowArgumentException()
    {
        var taskId = 999;
        var updateDto = new UpdateTaskDto { Title = "New Title" };
        
        _mockTaskRepository.Setup(x => x.GetByIdAsync(taskId))
            .ReturnsAsync((Domain.Entities.Task)null);

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _taskService.UpdateTaskAsync(taskId, updateDto, 1));
        
        Assert.Contains("Tarefa não encontrada", exception.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteTaskAsync_ShouldCreateHistoryRecord()
    {
        var taskId = 1;
        var userId = 1;
        var existingTask = new Domain.Entities.Task { Id = taskId };
        
        _mockTaskRepository.Setup(x => x.GetByIdAsync(taskId))
            .ReturnsAsync(existingTask);

        await _taskService.DeleteTaskAsync(taskId, userId);

        _mockHistoryRepository.Verify(x => x.CreateAsync(It.Is<TaskHistory>(h => 
            h.TaskId == taskId && 
            h.UserId == userId && 
            h.ChangeDescription == "Tarefa removida")), Times.Once);
        
        _mockTaskRepository.Verify(x => x.DeleteAsync(taskId), Times.Once);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetTaskHistoryAsync_ShouldReturnMappedHistory()
    {
        var taskId = 1;
        var historyList = new List<TaskHistory>
        {
            new TaskHistory
            {
                Id = 1,
                TaskId = taskId,
                UserId = 1,
                ModificationDate = DateTime.UtcNow,
                ChangeDescription = "Status alterado"
            }
        };
        
        _mockHistoryRepository.Setup(x => x.GetByTaskIdAsync(taskId))
            .ReturnsAsync(historyList);

        var result = await _taskService.GetTaskHistoryAsync(taskId);
        var resultList = result.ToList();

        Assert.Single(resultList);
        Assert.Equal("Status alterado", resultList[0].ChangeDescription);
    }
}