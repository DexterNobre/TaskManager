using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Application.Services;

public class ReportService : IReportService
{
    private readonly ITaskRepository _taskRepository;

    public ReportService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<PerformanceReportDto> GetAverageCompletedTasksLast30DaysAsync()
    {
        var average = await _taskRepository.GetAverageCompletedTasksLast30DaysAsync();
        
        return new PerformanceReportDto
        {
            AverageCompletedTasksLast30Days = average,
            GeneratedAt = DateTime.UtcNow
        };
    }
}