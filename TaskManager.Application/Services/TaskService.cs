using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ITaskCommentRepository _commentRepository;
    private readonly ITaskHistoryRepository _historyRepository;

    public TaskService(
        ITaskRepository taskRepository,
        ITaskCommentRepository commentRepository,
        ITaskHistoryRepository historyRepository)
    {
        _taskRepository = taskRepository;
        _commentRepository = commentRepository;
        _historyRepository = historyRepository;
    }

    public async System.Threading.Tasks.Task<IEnumerable<TaskDto>> GetTasksByProjectIdAsync(int projectId)
    {
        var tasks = await _taskRepository.GetByProjectIdAsync(projectId);
        return tasks.Select(MapToDto);
    }

    public async System.Threading.Tasks.Task<TaskDto?> GetTaskByIdAsync(int id)
    {
        var taskEntity = await _taskRepository.GetByIdAsync(id);
        return taskEntity != null ? MapToDto(taskEntity) : null;
    }

    public async System.Threading.Tasks.Task<TaskDto> CreateTaskAsync(int projectId, CreateTaskDto createTaskDto)
    {
        var taskCount = await _taskRepository.CountByProjectIdAsync(projectId);
        if (taskCount >= 20)
        {
            throw new InvalidOperationException("Um projeto pode ter no máximo 20 tarefas.");
        }

        var taskEntity = new Domain.Entities.Task
        {
            ProjectId = projectId,
            Title = createTaskDto.Title,
            Description = createTaskDto.Description,
            DueDate = createTaskDto.DueDate,
            Priority = createTaskDto.Priority,
            Status = StatusTarefa.Pendente,
            CreatedDate = DateTime.UtcNow,
            LastUpdatedDate = DateTime.UtcNow
        };

        var createdTask = await _taskRepository.CreateAsync(taskEntity);
        return MapToDto(createdTask);
    }

    public async System.Threading.Tasks.Task<TaskDto> UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto, int userId)
    {
        var existingTask = await _taskRepository.GetByIdAsync(taskId);
        if (existingTask == null)
        {
            throw new ArgumentException("Tarefa não encontrada.");
        }

        await RecordChanges(existingTask, updateTaskDto, userId);

        existingTask.Title = updateTaskDto.Title;
        existingTask.Description = updateTaskDto.Description;
        existingTask.DueDate = updateTaskDto.DueDate;
        existingTask.Status = updateTaskDto.Status;
        existingTask.LastUpdatedDate = DateTime.UtcNow;

        var updatedTask = await _taskRepository.UpdateAsync(existingTask);
        return MapToDto(updatedTask);
    }

    public async System.Threading.Tasks.Task DeleteTaskAsync(int id, int userId)
    {
        var taskEntity = await _taskRepository.GetByIdAsync(id);
        if (taskEntity != null)
        {
            await _historyRepository.CreateAsync(new TaskHistory
            {
                TaskId = id,
                UserId = userId,
                ModificationDate = DateTime.UtcNow,
                ChangeDescription = "Tarefa removida"
            });
        }

        await _taskRepository.DeleteAsync(id);
    }

    public async System.Threading.Tasks.Task<TaskCommentDto> AddCommentAsync(int taskId, CreateTaskCommentDto createCommentDto)
    {
        var comment = new TaskComment
        {
            TaskId = taskId,
            AuthorUserId = createCommentDto.AuthorUserId,
            Text = createCommentDto.Text,
            CreatedDate = DateTime.UtcNow
        };

        var createdComment = await _commentRepository.CreateAsync(comment);

        await _historyRepository.CreateAsync(new TaskHistory
        {
            TaskId = taskId,
            UserId = createCommentDto.AuthorUserId,
            ModificationDate = DateTime.UtcNow,
            ChangeDescription = $"Comentário adicionado: {createCommentDto.Text.Substring(0, Math.Min(50, createCommentDto.Text.Length))}..."
        });

        return new TaskCommentDto
        {
            Id = createdComment.Id,
            TaskId = createdComment.TaskId,
            AuthorUserId = createdComment.AuthorUserId,
            Text = createdComment.Text,
            CreatedDate = createdComment.CreatedDate
        };
    }

    public async System.Threading.Tasks.Task<IEnumerable<TaskHistoryDto>> GetTaskHistoryAsync(int taskId)
    {
        var history = await _historyRepository.GetByTaskIdAsync(taskId);
        return history.Select(h => new TaskHistoryDto
        {
            Id = h.Id,
            TaskId = h.TaskId,
            UserId = h.UserId,
            ModificationDate = h.ModificationDate,
            ChangeDescription = h.ChangeDescription,
            FieldChanged = h.FieldChanged,
            PreviousValue = h.PreviousValue,
            NewValue = h.NewValue
        });
    }

    private async System.Threading.Tasks.Task RecordChanges(Domain.Entities.Task existingTask, UpdateTaskDto updateDto, int userId)
    {
        var changes = new List<TaskHistory>();

        if (existingTask.Title != updateDto.Title)
        {
            changes.Add(new TaskHistory
            {
                TaskId = existingTask.Id,
                UserId = userId,
                ModificationDate = DateTime.UtcNow,
                ChangeDescription = "Título alterado",
                FieldChanged = "Title",
                PreviousValue = existingTask.Title,
                NewValue = updateDto.Title
            });
        }

        if (existingTask.Description != updateDto.Description)
        {
            changes.Add(new TaskHistory
            {
                TaskId = existingTask.Id,
                UserId = userId,
                ModificationDate = DateTime.UtcNow,
                ChangeDescription = "Descrição alterada",
                FieldChanged = "Description",
                PreviousValue = existingTask.Description,
                NewValue = updateDto.Description
            });
        }

        if (existingTask.Status != updateDto.Status)
        {
            changes.Add(new TaskHistory
            {
                TaskId = existingTask.Id,
                UserId = userId,
                ModificationDate = DateTime.UtcNow,
                ChangeDescription = $"Status alterado de {existingTask.Status} para {updateDto.Status}",
                FieldChanged = "Status",
                PreviousValue = existingTask.Status.ToString(),
                NewValue = updateDto.Status.ToString()
            });
        }

        if (existingTask.DueDate != updateDto.DueDate)
        {
            changes.Add(new TaskHistory
            {
                TaskId = existingTask.Id,
                UserId = userId,
                ModificationDate = DateTime.UtcNow,
                ChangeDescription = "Data de vencimento alterada",
                FieldChanged = "DueDate",
                PreviousValue = existingTask.DueDate?.ToString("yyyy-MM-dd"),
                NewValue = updateDto.DueDate?.ToString("yyyy-MM-dd")
            });
        }

        foreach (var change in changes)
        {
            await _historyRepository.CreateAsync(change);
        }
    }

    private static TaskDto MapToDto(Domain.Entities.Task taskEntity)
    {
        return new TaskDto
        {
            Id = taskEntity.Id,
            ProjectId = taskEntity.ProjectId,
            Title = taskEntity.Title,
            Description = taskEntity.Description,
            DueDate = taskEntity.DueDate,
            Status = taskEntity.Status,
            Priority = taskEntity.Priority,
            CreatedDate = taskEntity.CreatedDate,
            LastUpdatedDate = taskEntity.LastUpdatedDate
        };
    }
}