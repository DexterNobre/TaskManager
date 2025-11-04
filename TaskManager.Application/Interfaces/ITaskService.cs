using TaskManager.Application.DTOs;

namespace TaskManager.Application.Interfaces;

public interface ITaskService
{
    System.Threading.Tasks.Task<IEnumerable<TaskDto>> GetTasksByProjectIdAsync(int projectId);
    System.Threading.Tasks.Task<TaskDto?> GetTaskByIdAsync(int id);
    System.Threading.Tasks.Task<TaskDto> CreateTaskAsync(int projectId, CreateTaskDto createTaskDto);
    System.Threading.Tasks.Task<TaskDto> UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto, int userId);
    System.Threading.Tasks.Task DeleteTaskAsync(int id, int userId);
    System.Threading.Tasks.Task<TaskCommentDto> AddCommentAsync(int taskId, CreateTaskCommentDto createCommentDto);
    System.Threading.Tasks.Task<IEnumerable<TaskHistoryDto>> GetTaskHistoryAsync(int taskId);
}