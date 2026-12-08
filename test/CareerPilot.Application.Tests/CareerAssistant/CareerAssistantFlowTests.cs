using System.Linq;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.CareerAssistant;
using CareerPilot.Dtos.CareerNotes;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;
using CareerPilot.Repositories.Matching;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.CareerAssistant;

public class CareerAssistantFlowTests : CareerPilotApplicationTestBase
{
    private const string Question = "Kubernetes deneyimim nedir";

    private static readonly JobSaveDto Job = new("Platform Engineer", "Acme", "Kubernetes ve Docker ile çalışacak.", ["Kubernetes"],
        ["Docker"], [], null, null, null, JobWorkMode.Remote, EmploymentType.FullTime, null, null);

    private ITextEmbeddingRepository TextEmbeddingRepository => GetRequiredService<ITextEmbeddingRepository>();

    private async Task<CareerAssistantAnswerDto> AskAndProcessAsync(string question = Question)
    {
        var queued = await CareerAssistantAppService.AskAsync(new CareerAssistantQuestionDto(question, null));
        queued.Kind.ShouldBe(AiTaskKind.CareerAssistant);
        queued.Status.ShouldBe(AiTaskStatus.Pending);
        queued.AssistantAnswer.ShouldBeNull();

        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();
        var task = await AiTaskAppService.GetAsync(queued.Id);
        task.Status.ShouldBe(AiTaskStatus.Completed);
        task.ModelName.ShouldBe(FakeCareerAssistantProvider.ModelName);
        return task.AssistantAnswer.ShouldNotBeNull();
    }

    [Fact]
    public async Task Answers_cite_only_the_users_own_resume_jobs_and_notes()
    {
        var document = await UploadApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        var note = await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Mülakat", "Acme mülakatında Kubernetes deneyimim soruldu.", null));
        await AsUserAsync(TestUsers.Mehmet, async () =>
            await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Gizli", "Kubernetes deneyimim gizli kalsın.", null)));

        var answer = await AskAndProcessAsync();

        answer.Grounded.ShouldBeTrue();
        answer.RetrievalMode.ShouldBe(AssistantRetrievalMode.Semantic);
        answer.SearchedSourceCount.ShouldBe(CareerAssistantProvider.LastRequest!.Sources.Count);
        answer.Citations.ShouldNotBeEmpty();
        answer.Citations.ShouldContain(c => c.SourceType == AssistantSourceType.Note && c.SourceId == note.Id && c.Label == "Mülakat");
        answer.Citations.ShouldAllBe(c => c.SourceId == document.Id || c.SourceId == job.Id || c.SourceId == note.Id);
        answer.Citations.Select(c => c.Id).ShouldBe(CareerAssistantProvider.LastRequest.Sources.Select(s => s.Id));
        answer.Answer.ShouldContain("[S1]");

        CareerAssistantProvider.LastRequest.Question.ShouldBe(Question);
        CareerAssistantProvider.LastRequest.Sources.ShouldNotContain(s => s.Text.Contains("gizli"));

        // The question is embedded for the search only and never stored.
        EmbeddingProvider.Requests.ShouldContain(r => r.InputType == EmbeddingConstants.QuestionInputType && r.Inputs.Single() == Question);
        var stored = await WithUnitOfWorkAsync(() => TextEmbeddingRepository.GetListAsync());
        stored.ShouldNotContain(e => e.OwnerUserId == TestUsers.Mehmet.Id);
        stored.ShouldContain(e => e.SourceType == EmbeddingSourceType.Resume && e.SourceId == document.Id);
    }

    [Fact]
    public async Task Vectors_of_unchanged_sources_are_reused()
    {
        await AcceptAllConsentsAsync();
        await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Mülakat", "Acme mülakatında Kubernetes deneyimim soruldu.", null));

        await AskAndProcessAsync();
        var embedded = EmbeddingProvider.EmbeddedTextCount;
        await AskAndProcessAsync();

        // Only the new question is embedded again.
        (EmbeddingProvider.EmbeddedTextCount - embedded).ShouldBe(1);
    }

    [Fact]
    public async Task Without_sources_the_answer_is_marked_as_not_grounded()
    {
        await AcceptAllConsentsAsync();

        var answer = await AskAndProcessAsync();

        answer.RetrievalMode.ShouldBe(AssistantRetrievalMode.NoSources);
        answer.Grounded.ShouldBeFalse();
        answer.SearchedSourceCount.ShouldBe(0);
        answer.Citations.ShouldBeEmpty();
        answer.Answer.ShouldBe(FakeCareerAssistantProvider.NoSourcesAnswer);
        CareerAssistantProvider.LastRequest!.Sources.ShouldBeEmpty();
    }

    [Fact]
    public async Task Unrelated_sources_are_not_offered()
    {
        await AcceptAllConsentsAsync();
        await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Tatil", "Yazın Ege kıyılarında dinlenmek istiyorum.", null));

        var answer = await AskAndProcessAsync();

        answer.RetrievalMode.ShouldBe(AssistantRetrievalMode.Semantic);
        answer.SearchedSourceCount.ShouldBe(0);
        answer.Grounded.ShouldBeFalse();
    }

    [Fact]
    public async Task Citations_of_sources_that_were_not_sent_are_dropped()
    {
        await AcceptAllConsentsAsync();
        await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Mülakat", "Acme mülakatında Kubernetes deneyimim soruldu.", null));
        CareerAssistantProvider.Enqueue(CareerAssistantResult.Success(FakeCareerAssistantProvider.ModelName, "Uydurma [S9]", ["S9"], true));

        var answer = await AskAndProcessAsync();

        answer.Grounded.ShouldBeFalse();
        answer.Citations.ShouldBeEmpty();
    }

    [Fact]
    public async Task A_broken_embedding_answer_falls_back_to_the_word_search()
    {
        await AcceptAllConsentsAsync();
        var note = await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Mülakat", "Acme mülakatında Kubernetes deneyimlerim soruldu.", null));
        EmbeddingProvider.Enqueue(EmbeddingResult.Failed(LocalAiResponseClassifier.InvalidResponse));

        var answer = await AskAndProcessAsync();

        answer.RetrievalMode.ShouldBe(AssistantRetrievalMode.Lexical);
        answer.Grounded.ShouldBeTrue();
        answer.Citations.ShouldHaveSingleItem().SourceId.ShouldBe(note.Id);
    }

    [Fact]
    public async Task An_unavailable_embedding_model_is_retried_and_the_last_attempt_uses_the_word_search()
    {
        await AcceptAllConsentsAsync();
        await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Mülakat", "Acme mülakatında Kubernetes deneyimim soruldu.", null));
        for (var i = 0; i < AiTaskConstants.MaxAttemptCount; i++)
        {
            EmbeddingProvider.Enqueue(EmbeddingResult.Failed(LocalAiResponseClassifier.Unavailable));
        }

        var queued = await CareerAssistantAppService.AskAsync(new CareerAssistantQuestionDto(Question, null));
        for (var attempt = 1; attempt < AiTaskConstants.MaxAttemptCount; attempt++)
        {
            (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();
            var pending = await AiTaskAppService.GetAsync(queued.Id);
            pending.Status.ShouldBe(AiTaskStatus.Pending);
            pending.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.Unavailable);
            Clock.Advance(System.TimeSpan.FromHours(1));
        }

        CareerAssistantProvider.CallCount.ShouldBe(0);
        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();

        var task = await AiTaskAppService.GetAsync(queued.Id);
        task.Status.ShouldBe(AiTaskStatus.Completed);
        task.AssistantAnswer!.RetrievalMode.ShouldBe(AssistantRetrievalMode.Lexical);
        task.AssistantAnswer.Grounded.ShouldBeTrue();
    }

    [Fact]
    public async Task Asking_needs_the_ai_processing_consent()
    {
        (await Should.ThrowAsync<BusinessException>(CareerAssistantAppService.AskAsync(new CareerAssistantQuestionDto(Question, null))))
            .Code.ShouldBe(ExceptionCodes.Consent.Required);
    }

    [Fact]
    public async Task The_history_is_sent_with_the_question()
    {
        await AcceptAllConsentsAsync();
        var history = Enumerable.Range(0, CareerAssistantConstants.MaxHistoryMessages)
            .Select(i => new CareerAssistantMessageDto(i % 2 == 0 ? AiChatRole.User : AiChatRole.Assistant, $"Mesaj {i}"))
            .ToList();

        await CareerAssistantAppService.AskAsync(new CareerAssistantQuestionDto(Question, history));
        await AiTaskProcessor.ProcessNextAsync();

        CareerAssistantProvider.LastRequest!.History.Select(m => m.Content).ShouldBe(history.Select(m => m.Content));
    }
}
