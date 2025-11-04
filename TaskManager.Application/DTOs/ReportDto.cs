namespace TaskManager.Application.DTOs;

public class PerformanceReportDto
{
    public double AverageCompletedTasksLast30Days { get; set; }
    public DateTime GeneratedAt { get; set; }
}