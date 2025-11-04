using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>
    /// Relatório de desempenho - média de tarefas concluídas (requer header X-Role: Manager)
    /// </summary>
    /// <returns>Relatório de desempenho</returns>
    [HttpGet("performance/average-completed-tasks-30-days")]
    public async Task<ActionResult<PerformanceReportDto>> GetAverageCompletedTasksLast30Days()
    {
        // Validar papel de gerente através de header (conforme especificado)
        var roleHeader = Request.Headers["X-Role"].FirstOrDefault();
        if (string.IsNullOrEmpty(roleHeader) || !roleHeader.Equals("Manager", StringComparison.OrdinalIgnoreCase))
        {
            return Forbid("Acesso negado. Apenas gerentes podem acessar relatórios.");
        }

        try
        {
            var report = await _reportService.GetAverageCompletedTasksLast30DaysAsync();
            return Ok(report);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}