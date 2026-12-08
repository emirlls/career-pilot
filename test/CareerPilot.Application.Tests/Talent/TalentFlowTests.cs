using System;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Dtos.Documents;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using CareerPilot.Repositories.Matching;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Talent;

public class TalentFlowTests : TalentTestBase
{
    private static readonly JobSaveDto BackendJob = new(".NET Developer", "Acme", "ABP ve PostgreSQL", ["C#", "Kubernetes"], null, null,
        2, null, "İzmir", JobWorkMode.Hybrid, EmploymentType.FullTime, null, null);

    [Fact]
    public async Task A_resume_copy_is_analysed_reviewed_approved_indexed_and_found_with_evidence()
    {
        using var company = InCompany(CompanyA);
        var candidate = await CreateCandidateAsync(tags: "backend");

        var resume = await AddIndexedResumeAsync(candidate.Id);

        resume.Version.ShouldBe(1);
        resume.ParseStatus.ShouldBe(ResumeParseStatus.Approved);
        resume.IndexStatus.ShouldBe(CandidateIndexStatus.Indexed);
        resume.IsCurrent.ShouldBeTrue();
        resume.UploadedByUserId.ShouldBe(TestUsers.Ayse.Id);
        resume.ExtractedText.ShouldBe(FakeResumeParsingProvider.ExtractedText);
        (await CandidateAppService.GetAsync(candidate.Id)).CurrentResumeId.ShouldBe(resume.Id);

        var result = await TalentSearchAppService.SearchAsync(new TalentSearchDto
        {
            RequiredSkills = ["C#"],
            PreferredSkills = ["Kubernetes"],
            Text = "backend developer"
        });

        result.ComparedCount.ShouldBe(1);
        result.PoolTruncated.ShouldBeFalse();
        result.TextMode.ShouldBe(TalentTextSearchMode.Semantic);
        result.SemanticMatchingUsed.ShouldBeTrue();
        var item = result.Items.ShouldHaveSingleItem();
        item.ResumeAvailability.ShouldBe(CandidateResumeAvailability.Approved);
        item.Match.ShouldNotBeNull().MatchedSkills.ShouldContain("C#");
        item.Match.MissingSkills.Concat(item.Match.SemanticSkills).Concat(item.Match.RelatedSkills).ShouldContain("Kubernetes");
        item.TextRelevance.ShouldNotBeNull().Mode.ShouldBe(TalentTextSearchMode.Semantic);
        item.TextRelevance.IsRelevant.ShouldBeTrue();
        item.TextRelevance.Evidence.ShouldNotBeNull().ShouldContain("Backend Developer");
        item.Uncertainties.ShouldNotContain(TalentConstants.Uncertainties.NotIndexed);
        EmbeddingProvider.Requests.ShouldContain(r => r.InputType == EmbeddingConstants.SearchInputType);
    }

    [Fact]
    public async Task Candidates_without_an_approved_resume_are_listed_last_with_the_reason_never_hidden()
    {
        using var company = InCompany(CompanyA);
        var withResume = await CreateCandidateAsync("Zeynep Kaya");
        await AddIndexedResumeAsync(withResume.Id);
        var unapproved = await CreateCandidateAsync("Ali Can");
        await CandidateResumeAppService.UploadAsync(unapproved.Id, new ResumeDocumentUploadDto
        {
            File = File("cv.docx", ResumeDocumentConstants.GenericBinaryContentType, TestDocuments.Docx)
        });
        var empty = await CreateCandidateAsync("Elif Su");

        var result = await TalentSearchAppService.SearchAsync(new TalentSearchDto { RequiredSkills = ["C#"] });

        result.Items.Select(i => i.CandidateId).First().ShouldBe(withResume.Id);
        var waiting = result.Items.Single(i => i.CandidateId == unapproved.Id);
        waiting.ResumeAvailability.ShouldBe(CandidateResumeAvailability.NotApproved);
        waiting.Match.ShouldBeNull();
        waiting.Uncertainties.ShouldBe([TalentConstants.Uncertainties.NoApprovedResume]);
        result.Items.Single(i => i.CandidateId == empty.Id).ResumeAvailability.ShouldBe(CandidateResumeAvailability.NoResume);
    }

    [Fact]
    public async Task Without_the_embedding_model_the_search_falls_back_to_words_and_says_so()
    {
        using var company = InCompany(CompanyA);
        var candidate = await CreateCandidateAsync();
        await AddIndexedResumeAsync(candidate.Id);
        EmbeddingProvider.Enqueue(EmbeddingResult.Failed(LocalAiResponseClassifier.Unavailable));

        var result = await TalentSearchAppService.SearchAsync(new TalentSearchDto { Text = "backend developer" });

        result.TextMode.ShouldBe(TalentTextSearchMode.Lexical);
        var item = result.Items.ShouldHaveSingleItem();
        item.TextRelevance.ShouldNotBeNull().Mode.ShouldBe(TalentTextSearchMode.Lexical);
        item.TextRelevance.IsRelevant.ShouldBeTrue();
        item.Uncertainties.ShouldContain(TalentConstants.Uncertainties.SemanticUnavailable);
        item.Uncertainties.ShouldContain(TalentConstants.Uncertainties.LexicalOnly);
    }

    [Fact]
    public async Task A_search_needs_a_criterion_and_a_position_needs_requirements()
    {
        using var company = InCompany(CompanyA);
        await Should.ThrowAsync<Volo.Abp.Validation.AbpValidationException>(TalentSearchAppService.SearchAsync(new TalentSearchDto()));

        var job = await JobAppService.CreateCompanyAsync(BackendJob with { RequiredSkills = [], MinimumExperienceYears = null });
        (await Should.ThrowAsync<BusinessException>(TalentSearchAppService.SearchForJobAsync(job.Id, new TalentJobSearchDto())))
            .Code.ShouldBe(ExceptionCodes.TalentSearch.JobHasNoCriteria);
    }

    [Fact]
    public async Task Candidates_of_one_company_are_invisible_to_another()
    {
        Guid candidateId;
        using (InCompany(CompanyA))
        {
            candidateId = (await CreateCandidateAsync()).Id;
        }

        await JoinAsync(CompanyB, TestUsers.Mehmet, CompanyRole.Recruiter);
        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            using var company = InCompany(CompanyB);
            (await Should.ThrowAsync<BusinessException>(CandidateAppService.GetAsync(candidateId))).Code.ShouldBe(ExceptionCodes.Candidate.NotFound);
            (await CandidateAppService.GetListAsync(new CandidateListInput())).TotalCount.ShouldBe(0);
            (await TalentSearchAppService.SearchAsync(new TalentSearchDto { Text = "backend" })).Items.ShouldBeEmpty();
        });
    }

    [Fact]
    public async Task Only_active_members_of_the_selected_company_get_in()
    {
        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            using var company = InCompany(CompanyA);
            (await Should.ThrowAsync<BusinessException>(CandidateAppService.GetListAsync(new CandidateListInput())))
                .Code.ShouldBe(ExceptionCodes.CompanyMembership.MembershipRequired);
        });

        (await Should.ThrowAsync<BusinessException>(CandidateAppService.GetListAsync(new CandidateListInput())))
            .Code.ShouldBe(ExceptionCodes.Candidate.TenantRequired);
    }

    [Fact]
    public async Task Notes_keep_their_author_and_only_the_author_changes_them()
    {
        await JoinAsync(CompanyA, TestUsers.Mehmet, CompanyRole.HiringManager);
        using var company = InCompany(CompanyA);
        var candidate = await CreateCandidateAsync();
        var note = await CandidateNoteAppService.CreateAsync(candidate.Id, new CandidateNoteSaveDto(" Telefon görüşmesi olumlu "));

        note.AuthorUserId.ShouldBe(TestUsers.Ayse.Id);
        note.Content.ShouldBe("Telefon görüşmesi olumlu");
        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            (await Should.ThrowAsync<BusinessException>(CandidateNoteAppService.UpdateAsync(candidate.Id, note.Id, new CandidateNoteSaveDto("x"))))
                .Code.ShouldBe(ExceptionCodes.CandidateNote.AuthorRequired);
            (await Should.ThrowAsync<BusinessException>(CandidateNoteAppService.DeleteAsync(candidate.Id, note.Id)))
                .Code.ShouldBe(ExceptionCodes.CandidateNote.AuthorRequired);
        });

        var updated = await CandidateNoteAppService.UpdateAsync(candidate.Id, note.Id, new CandidateNoteSaveDto("İkinci görüşme planlandı"));
        updated.LastEditedByUserId.ShouldBe(TestUsers.Ayse.Id);
        updated.LastModificationTime.ShouldNotBeNull();

        var audit = await CandidateAppService.GetAuditListAsync(candidate.Id, new TalentAuditListInput());
        audit.Items.Select(a => a.Action).ShouldBe(
            [TalentAuditAction.NoteUpdated, TalentAuditAction.NoteAdded, TalentAuditAction.CandidateCreated], ignoreOrder: true);
        audit.Items.ShouldAllBe(a => a.ActorUserId == TestUsers.Ayse.Id);
        audit.Items.ShouldAllBe(a => a.Details == null || !a.Details.Contains("görüşme"));
    }

    [Fact]
    public async Task People_move_candidates_and_evaluate_them_while_search_changes_nothing()
    {
        await JoinAsync(CompanyA, TestUsers.Mehmet, CompanyRole.HiringManager);
        using var company = InCompany(CompanyA);
        var job = await JobAppService.CreateCompanyAsync(BackendJob);
        var candidate = await CreateCandidateAsync();
        await AddIndexedResumeAsync(candidate.Id);

        var entry = await TalentPipelineAppService.AddAsync(new PipelineEntryCreateDto(candidate.Id, job.Id));
        (await Should.ThrowAsync<BusinessException>(TalentPipelineAppService.AddAsync(new PipelineEntryCreateDto(candidate.Id, job.Id))))
            .Code.ShouldBe(ExceptionCodes.Pipeline.AlreadyExists);

        var ranking = await TalentSearchAppService.SearchForJobAsync(job.Id, new TalentJobSearchDto { PipelineOnly = true });
        var item = ranking.Items.ShouldHaveSingleItem();
        item.Match.ShouldNotBeNull().MatchedSkills.ShouldContain("C#");
        (await TalentPipelineAppService.GetAsync(entry.Id)).Stage.ShouldBe(PipelineStage.Sourced);

        await TalentPipelineAppService.ChangeStageAsync(entry.Id, new PipelineStageUpdateDto(PipelineStage.Screening, null));
        await AsUserAsync(TestUsers.Mehmet, () => TalentPipelineAppService.SaveEvaluationAsync(entry.Id,
            new CandidateEvaluationSaveDto(EvaluationRecommendation.Yes, "Teknik olarak güçlü", [new EvaluationCriterionDto("C#", 4, null)])));
        await TalentPipelineAppService.SaveEvaluationAsync(entry.Id, new CandidateEvaluationSaveDto(EvaluationRecommendation.No, "Deneyim az", null));
        await TalentPipelineAppService.SaveEvaluationAsync(entry.Id, new CandidateEvaluationSaveDto(EvaluationRecommendation.Neutral, "Tekrar baktım", null));
        var moved = await TalentPipelineAppService.ChangeStageAsync(entry.Id, new PipelineStageUpdateDto(PipelineStage.Rejected, "Pozisyon kapandı"));

        moved.History.Select(h => h.Stage).ShouldBe([PipelineStage.Sourced, PipelineStage.Screening, PipelineStage.Rejected]);
        moved.History.ShouldAllBe(h => h.ChangedByUserId == TestUsers.Ayse.Id);
        var evaluations = await TalentPipelineAppService.GetEvaluationsAsync(entry.Id);
        evaluations.Count.ShouldBe(2);
        evaluations.Single(e => e.EvaluatorUserId == TestUsers.Ayse.Id).Recommendation.ShouldBe(EvaluationRecommendation.Neutral);
        (await TalentPipelineAppService.GetListByJobAsync(job.Id, new PipelineEntryListInput { Stage = PipelineStage.Rejected }))
            .ShouldHaveSingleItem();
    }

    [Fact]
    public async Task An_archived_candidate_is_left_out_of_searches_and_takes_nothing_new()
    {
        using var company = InCompany(CompanyA);
        var candidate = await CreateCandidateAsync();
        await AddIndexedResumeAsync(candidate.Id);

        await CandidateAppService.ArchiveAsync(candidate.Id);

        (await TalentSearchAppService.SearchAsync(new TalentSearchDto { Text = "backend" })).Items.ShouldBeEmpty();
        (await TalentSearchAppService.SearchAsync(new TalentSearchDto { Text = "backend", IncludeArchived = true })).Items.ShouldHaveSingleItem();
        (await Should.ThrowAsync<BusinessException>(CandidateNoteAppService.CreateAsync(candidate.Id, new CandidateNoteSaveDto("x"))))
            .Code.ShouldBe(ExceptionCodes.Candidate.Archived);
    }

    [Fact]
    public async Task A_newer_approved_version_replaces_the_searched_one()
    {
        using var company = InCompany(CompanyA);
        var candidate = await CreateCandidateAsync();
        var first = await AddIndexedResumeAsync(candidate.Id);

        var second = await AddIndexedResumeAsync(candidate.Id);

        second.Version.ShouldBe(2);
        second.IsCurrent.ShouldBeTrue();
        (await CandidateResumeAppService.GetAsync(candidate.Id, first.Id)).IsCurrent.ShouldBeFalse();
        (await GetRequiredService<ITextEmbeddingRepository>().GetCompanyListAsync(
                CompanyA, EmbeddingSourceType.CandidateResume, [first.Id], FakeEmbeddingProvider.ModelName, FakeEmbeddingProvider.InputVersion))
            .ShouldBeEmpty();
    }

    [Fact]
    public async Task Erasing_a_candidate_removes_their_data_but_keeps_the_audit_trail()
    {
        using var company = InCompany(CompanyA);
        var job = await JobAppService.CreateCompanyAsync(BackendJob);
        var candidate = await CreateCandidateAsync();
        var resume = await AddIndexedResumeAsync(candidate.Id);
        await CandidateNoteAppService.CreateAsync(candidate.Id, new CandidateNoteSaveDto("Not"));
        var entry = await TalentPipelineAppService.AddAsync(new PipelineEntryCreateDto(candidate.Id, job.Id));
        await TalentPipelineAppService.SaveEvaluationAsync(entry.Id, new CandidateEvaluationSaveDto(EvaluationRecommendation.Yes, "İyi", null));

        await CandidateAppService.DeleteAsync(candidate.Id);

        (await Should.ThrowAsync<BusinessException>(CandidateAppService.GetAsync(candidate.Id))).Code.ShouldBe(ExceptionCodes.Candidate.NotFound);
        (await Should.ThrowAsync<BusinessException>(TalentPipelineAppService.GetAsync(entry.Id))).Code.ShouldBe(ExceptionCodes.Pipeline.NotFound);
        (await TalentPipelineAppService.GetListByJobAsync(job.Id, new PipelineEntryListInput())).ShouldBeEmpty();
        (await GetRequiredService<ITextEmbeddingRepository>().GetCompanyListAsync(
                CompanyA, EmbeddingSourceType.CandidateResume, [resume.Id], FakeEmbeddingProvider.ModelName, FakeEmbeddingProvider.InputVersion))
            .ShouldBeEmpty();
        GetRequiredService<Blobs.InMemoryBlobProvider>().Count.ShouldBe(0);
        var audit = await CandidateAppService.GetAuditListAsync(candidate.Id, new TalentAuditListInput());
        audit.Items.First().Action.ShouldBe(TalentAuditAction.CandidateDeleted);
    }
}
