using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet("projects/{projectId}/tasks")]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasksByProject(int projectId)
    {
        var tasks = await _taskService.GetTasksByProjectIdAsync(projectId);
        return Ok(tasks);
    }

    [HttpGet("tasks/{id}")]
    public async Task<ActionResult<TaskDto>> GetTask(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null)
            return NotFound();

        return Ok(task);
    }

    [HttpPost("projects/{projectId}/tasks")]
    public async Task<ActionResult<TaskDto>> CreateTask(int projectId, CreateTaskDto createTaskDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var task = await _taskService.CreateTaskAsync(projectId, createTaskDto);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Atualiza uma tarefa (requer header X-User-Id)
    /// </summary>
    /// <param name="id">ID da tarefa</param>
    /// <param name="updateTaskDto">Dados para atualização</param>
    /// <returns>Tarefa atualizada</returns>
    [HttpPut("tasks/{id}")]
    public async Task<ActionResult<TaskDto>> UpdateTask(int id, UpdateTaskDto updateTaskDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Simular usuário através de header (conforme especificado)
        var userIdHeader = Request.Headers["X-User-Id"].FirstOrDefault();
        if (!int.TryParse(userIdHeader, out int userId) || userId <= 0)
        {
            return BadRequest("Header X-User-Id é obrigatório e deve ser um número válido.");
        }

        try
        {
            var task = await _taskService.UpdateTaskAsync(id, updateTaskDto, userId);
            return Ok(task);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("tasks/{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        // Simular usuário através de header
        var userIdHeader = Request.Headers["X-User-Id"].FirstOrDefault();
        if (!int.TryParse(userIdHeader, out int userId) || userId <= 0)
        {
            return BadRequest("Header X-User-Id é obrigatório e deve ser um número válido.");
        }

        try
        {
            await _taskService.DeleteTaskAsync(id, userId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("tasks/{taskId}/comments")]
    public async Task<ActionResult<TaskCommentDto>> AddComment(int taskId, CreateTaskCommentDto createCommentDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var comment = await _taskService.AddCommentAsync(taskId, createCommentDto);
            return CreatedAtAction(nameof(GetTask), new { id = taskId }, comment);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("tasks/{taskId}/history")]
    public async Task<ActionResult<IEnumerable<TaskHistoryDto>>> GetTaskHistory(int taskId)
    {
        var history = await _taskService.GetTaskHistoryAsync(taskId);
        return Ok(history);
    }
}