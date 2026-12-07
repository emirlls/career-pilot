using CareerPilot.Entities.AiTasks;
using CareerPilot.Enums.AiTasks;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Domain.Tests.AiTasks;

public sealed class AiTaskTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void New_task_starts_pending_and_can_complete_after_processing()
    {
        var task = Create();

        Assert.Equal(AiTaskStatus.Pending, task.Status);

        task.Start(Now);
        task.Complete("answer", "local-model", Now.AddSeconds(4));

        Assert.Equal(AiTaskStatus.Completed, task.Status);
        Assert.Equal("answer", task.Result);
        Assert.Equal("local-model", task.ModelName);
        Assert.Equal(Now, task.StartedAt);
        Assert.Equal(Now.AddSeconds(4), task.CompletedAt);
    }

    [Fact]
    public void Task_cannot_complete_before_processing()
    {
        var task = Create();

        Assert.Throws<BusinessException>(() => task.Complete("answer", "local-model", Now));
    }

    [Fact]
    public void Failed_task_cannot_be_completed()
    {
        var task = Create();
        task.Start(Now);
        task.Fail("CareerPilot:LocalAiService:001", Now.AddSeconds(4));

        Assert.Equal(AiTaskStatus.Failed, task.Status);
        Assert.Throws<BusinessException>(() => task.Complete("answer", "local-model", Now.AddSeconds(5)));
    }

    [Fact]
    public void Stale_processing_task_can_be_reclaimed()
    {
        var task = Create();
        task.Start(Now);

        task.Start(Now.AddMinutes(31));

        Assert.Equal(AiTaskStatus.Processing, task.Status);
        Assert.Equal(Now.AddMinutes(31), task.StartedAt);
    }

    private static AiTask Create() => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        Guid.NewGuid(),
        "{\"messages\":[{\"role\":\"user\",\"content\":\"hello\"}]}");
}
