using System;
using System.Threading.Tasks;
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

public class CareerNoteFlowTests : CareerPilotApplicationTestBase
{
    private static readonly JobSaveDto Job = new("Backend Developer", "Acme", "C# ve Kubernetes.", ["Kubernetes"], [], [], null, null,
        null, JobWorkMode.Remote, EmploymentType.FullTime, null, null);

    private ITextEmbeddingRepository TextEmbeddingRepository => GetRequiredService<ITextEmbeddingRepository>();

    [Fact]
    public async Task Notes_are_created_searched_updated_and_deleted_by_their_owner()
    {
        var job = await JobAppService.CreatePersonalAsync(Job);
        var note = await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto(" Mülakat ", " Kubernetes soruldu. ", job.Id));
        await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Plan", "Sertifika al.", null));

        note.Title.ShouldBe("Mülakat");
        note.Content.ShouldBe("Kubernetes soruldu.");
        note.JobId.ShouldBe(job.Id);
        (await CareerNoteAppService.GetListAsync(new CareerNoteListInput())).TotalCount.ShouldBe(2);
        (await CareerNoteAppService.GetListAsync(new CareerNoteListInput { JobId = job.Id })).Items.ShouldHaveSingleItem().Id.ShouldBe(note.Id);
        (await CareerNoteAppService.GetListAsync(new CareerNoteListInput { Filter = "KUBERNETES" })).Items.ShouldHaveSingleItem().Id.ShouldBe(note.Id);

        var updated = await CareerNoteAppService.UpdateAsync(note.Id, new CareerNoteSaveDto("Mülakat", "Docker soruldu.", null));
        updated.JobId.ShouldBeNull();
        updated.LastModificationTime.ShouldNotBeNull();

        await CareerNoteAppService.DeleteAsync(note.Id);
        (await Should.ThrowAsync<BusinessException>(CareerNoteAppService.GetAsync(note.Id))).Code.ShouldBe(ExceptionCodes.CareerNote.NotFound);
    }

    [Fact]
    public async Task Notes_and_their_jobs_belong_to_one_user()
    {
        var job = await JobAppService.CreatePersonalAsync(Job);
        var note = await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Mülakat", "Kubernetes soruldu.", job.Id));

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            (await Should.ThrowAsync<BusinessException>(CareerNoteAppService.GetAsync(note.Id))).Code.ShouldBe(ExceptionCodes.CareerNote.NotFound);
            (await Should.ThrowAsync<BusinessException>(CareerNoteAppService.UpdateAsync(note.Id, new CareerNoteSaveDto("x", "y", null))))
                .Code.ShouldBe(ExceptionCodes.CareerNote.NotFound);
            (await Should.ThrowAsync<BusinessException>(CareerNoteAppService.DeleteAsync(note.Id))).Code.ShouldBe(ExceptionCodes.CareerNote.NotFound);
            (await Should.ThrowAsync<BusinessException>(CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("x", "y", job.Id))))
                .Code.ShouldBe(ExceptionCodes.Job.NotFound);
            (await CareerNoteAppService.GetListAsync(new CareerNoteListInput())).TotalCount.ShouldBe(0);
        });
    }

    [Fact]
    public async Task Deleting_a_job_keeps_its_notes_and_deleting_a_note_removes_its_vectors()
    {
        await AcceptAllConsentsAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        var note = await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Mülakat", "Kubernetes deneyimim soruldu.", job.Id));
        await CareerAssistantAppService.AskAsync(new CareerAssistantQuestionDto("Kubernetes deneyimim nedir", null));
        await AiTaskProcessor.ProcessNextAsync();
        (await CountEmbeddingsAsync(EmbeddingSourceType.CareerNote, note.Id)).ShouldBeGreaterThan(0);
        (await CountEmbeddingsAsync(EmbeddingSourceType.JobPosting, job.Id)).ShouldBeGreaterThan(0);

        await JobAppService.DeletePersonalAsync(job.Id);
        (await CareerNoteAppService.GetAsync(note.Id)).JobId.ShouldBeNull();
        (await CountEmbeddingsAsync(EmbeddingSourceType.JobPosting, job.Id)).ShouldBe(0);

        await CareerNoteAppService.DeleteAsync(note.Id);
        (await CountEmbeddingsAsync(EmbeddingSourceType.CareerNote, note.Id)).ShouldBe(0);
    }

    private async Task<int> CountEmbeddingsAsync(EmbeddingSourceType sourceType, Guid sourceId)
    {
        var embeddings = await WithUnitOfWorkAsync(() => TextEmbeddingRepository.GetListAsync(e => e.SourceType == sourceType && e.SourceId == sourceId));
        return embeddings.Count;
    }
}
