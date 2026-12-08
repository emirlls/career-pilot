using System;
using CareerPilot.Constants;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.AiTasks;

public class AiTaskTests
{
    private static readonly DateTime Now = new(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StaleBefore = Now.AddMinutes(-AiTaskConstants.StaleProcessingMinutes);

    private static AiTask NewTask() => new(Guid.NewGuid(), Guid.NewGuid(), null, AiTaskKind.Chat, "{\"messages\":[]}", Now);

    [Fact]
    public void A_started_task_completes_with_the_answer()
    {
        var aiTask = NewTask();

        aiTask.Start(Now, StaleBefore);
        aiTask.Complete("Merhaba", "qwen3:4b", Now.AddMinutes(1));

        aiTask.Status.ShouldBe(AiTaskStatus.Completed);
        aiTask.AttemptCount.ShouldBe(1);
        aiTask.Result.ShouldBe("Merhaba");
        aiTask.ModelName.ShouldBe("qwen3:4b");
    }

    [Fact]
    public void A_transient_failure_is_retried_with_backoff_until_the_attempts_are_used_up()
    {
        var aiTask = NewTask();

        aiTask.Start(Now, StaleBefore);
        aiTask.RetryOrFail(ExceptionCodes.LocalAiService.Unavailable, Now);
        aiTask.Status.ShouldBe(AiTaskStatus.Pending);
        aiTask.NextAttemptAt.ShouldBe(Now.AddMinutes(1));
        aiTask.CanStart(Now, StaleBefore).ShouldBeFalse();

        for (var attempt = 2; attempt <= AiTaskConstants.MaxAttemptCount; attempt++)
        {
            aiTask.Start(aiTask.NextAttemptAt, StaleBefore);
            aiTask.RetryOrFail(ExceptionCodes.LocalAiService.Unavailable, aiTask.StartedAt!.Value);
        }

        aiTask.Status.ShouldBe(AiTaskStatus.Failed);
        aiTask.AttemptCount.ShouldBe(AiTaskConstants.MaxAttemptCount);
        aiTask.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.Unavailable);
    }

    [Fact]
    public void A_task_stuck_in_processing_can_be_claimed_again()
    {
        var aiTask = NewTask();
        aiTask.Start(Now, StaleBefore);

        aiTask.CanStart(Now.AddMinutes(1), Now.AddMinutes(1).AddMinutes(-AiTaskConstants.StaleProcessingMinutes)).ShouldBeFalse();
        var later = Now.AddMinutes(AiTaskConstants.StaleProcessingMinutes + 1);
        aiTask.CanStart(later, later.AddMinutes(-AiTaskConstants.StaleProcessingMinutes)).ShouldBeTrue();
    }

    [Fact]
    public void Only_a_processing_task_can_be_completed()
    {
        var exception = Should.Throw<BusinessException>(() => NewTask().Complete("x", "model", Now));

        exception.Code.ShouldBe(ExceptionCodes.AiTask.InvalidState);
    }
}
