using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Enums;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Validation;
using Xunit;

namespace CareerPilot.Processors;

public class AiTaskProcessorTests : CareerPilotApplicationTestBase
{
    private async Task<AiTaskDto> CreateChatAsync(string content = "Merhaba")
    {
        await AcceptAllConsentsAsync();
        return await AiTaskAppService.CreateChatAsync(new AiChatTaskCreateDto([new AiChatMessageDto(AiChatRole.User, content)], null));
    }

    [Fact]
    public async Task A_queued_chat_is_answered_by_the_worker()
    {
        var created = await CreateChatAsync();
        created.Status.ShouldBe(AiTaskStatus.Pending);

        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();
        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeFalse();

        var completed = await AiTaskAppService.GetAsync(created.Id);
        completed.Status.ShouldBe(AiTaskStatus.Completed);
        completed.Result.ShouldBe("Yanıt: Merhaba");
        completed.ModelName.ShouldBe(FakeChatCompletionProvider.ModelName);
        ChatCompletionProvider.LastRequest!.Temperature.ShouldBe(AiTaskConstants.DefaultTemperature);
    }

    [Fact]
    public async Task A_busy_runtime_is_retried_later_and_a_bad_answer_fails_at_once()
    {
        var retried = await CreateChatAsync();
        ChatCompletionProvider.Enqueue(ChatCompletionResult.Failed(LocalAiResponseClassifier.Unavailable));
        await AiTaskProcessor.ProcessNextAsync();

        var waiting = await AiTaskAppService.GetAsync(retried.Id);
        waiting.Status.ShouldBe(AiTaskStatus.Pending);
        waiting.AttemptCount.ShouldBe(1);
        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeFalse("the retry waits for its backoff");

        var failed = await CreateChatAsync();
        ChatCompletionProvider.Enqueue(ChatCompletionResult.Failed(LocalAiResponseClassifier.InvalidResponse));
        await AiTaskProcessor.ProcessNextAsync();

        var result = await AiTaskAppService.GetAsync(failed.Id);
        result.Status.ShouldBe(AiTaskStatus.Failed);
        result.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.InvalidResponse);
    }

    [Fact]
    public async Task Invalid_chat_requests_are_rejected_before_queueing()
    {
        await Should.ThrowAsync<AbpValidationException>(CreateChatAsync(" "));
    }

    [Fact]
    public async Task A_task_is_visible_only_to_its_owner()
    {
        var created = await CreateChatAsync();

        var exception = await AsUserAsync(TestUsers.Mehmet, () => Should.ThrowAsync<BusinessException>(AiTaskAppService.GetAsync(created.Id)));

        exception.Code.ShouldBe(ExceptionCodes.AiTask.NotFound);
        (await AsUserAsync(TestUsers.Mehmet, () => AiTaskAppService.GetListAsync(new AiTaskListInput()))).TotalCount.ShouldBe(0);
    }
}
