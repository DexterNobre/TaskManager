using TaskManager.Application.DTOs;

namespace TaskManager.Application.Interfaces;

public interface IReportService
{
    System.Threading.Tasks.Task<PerformanceReportDto> GetAverageCompletedTasksLast30DaysAsync();
}