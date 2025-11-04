using Moq;
using TaskManager.Application.Services;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Tests.Services;

public class ReportServiceTests
{
    private readonly Mock<ITaskRepository> _mockTaskRepository;
    private readonly ReportService _reportService;

    public ReportServiceTests()
    {
        _mockTaskRepository = new Mock<ITaskRepository>();
        _reportService = new ReportService(_mockTaskRepository.Object);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetAverageCompletedTasksLast30DaysAsync_ShouldReturnCorrectAverage()
    {
        _mockTaskRepository.Setup(x => x.GetAverageCompletedTasksLast30DaysAsync())
            .ReturnsAsync(5.5);

        var result = await _reportService.GetAverageCompletedTasksLast30DaysAsync();

        Assert.Equal(5.5, result.AverageCompletedTasksLast30Days);
        Assert.True(result.GeneratedAt <= DateTime.UtcNow);
    }
}