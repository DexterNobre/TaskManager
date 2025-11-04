using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Tests.Services;

public class ValidationTests
{
    [Fact]
    public void StatusTarefa_EnumValues_ShouldBeCorrect()
    {
        Assert.Equal(1, (int)StatusTarefa.Pendente);
        Assert.Equal(2, (int)StatusTarefa.EmAndamento);
        Assert.Equal(3, (int)StatusTarefa.Concluida);
    }

    [Fact]
    public void PrioridadeTarefa_EnumValues_ShouldBeCorrect()
    {
        Assert.Equal(1, (int)PrioridadeTarefa.Baixa);
        Assert.Equal(2, (int)PrioridadeTarefa.Media);
        Assert.Equal(3, (int)PrioridadeTarefa.Alta);
    }

    [Fact]
    public void TaskEntity_ShouldHaveCorrectProperties()
    {
        var task = new Domain.Entities.Task
        {
            Id = 1,
            Title = "Test Task",
            Status = StatusTarefa.Pendente,
            Priority = PrioridadeTarefa.Alta,
            CreatedDate = DateTime.UtcNow
        };

        Assert.Equal(1, task.Id);
        Assert.Equal("Test Task", task.Title);
        Assert.Equal(StatusTarefa.Pendente, task.Status);
        Assert.Equal(PrioridadeTarefa.Alta, task.Priority);
    }

    [Fact]
    public void ProjectEntity_ShouldInitializeTasksCollection()
    {
        var project = new Project();
        
        Assert.NotNull(project.Tasks);
        Assert.Empty(project.Tasks);
    }
}