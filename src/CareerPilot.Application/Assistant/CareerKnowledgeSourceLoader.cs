using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using CareerPilot.Matching;
using CareerPilot.Profiles.Documents;
using CareerPilot.Profiles.JobMatches;
using CareerPilot.Repositories.CareerNotes;
using CareerPilot.Repositories.Documents;
using CareerPilot.Repositories.Jobs;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;

namespace CareerPilot.Assistant;

/// <summary>
/// Loads the only sources the assistant may use: the user's own resumes with an approved analysis, their saved
/// personal jobs and their notes. Nothing of another user, and no company data, is ever read here.
/// </summary>
public class CareerKnowledgeSourceLoader : ITransientDependency
{
    private const string ResumeTitle = "Özgeçmiş";
    private const string SkillsPrefix = "Beceriler: ";
    private const string LanguagesPrefix = "Diller: ";
    private const string RequiredPrefix = "Aranan nitelikler: ";
    private const string PreferredPrefix = "Tercih sebebi: ";
    private const string Separator = " — ";

    private readonly IResumeDocumentRepository _iResumeDocumentRepository;
    private readonly IResumeParseRepository _iResumeParseRepository;
    private readonly IJobRepository _iJobRepository;
    private readonly ICareerNoteRepository _iCareerNoteRepository;
    private readonly ResumeParseMapper _resumeParseMapper;
    private readonly JobMatchMapper _jobMatchMapper;
    private readonly IDataFilter _iDataFilter;
    private readonly IUnitOfWorkManager _iUnitOfWorkManager;

    public CareerKnowledgeSourceLoader(
        IResumeDocumentRepository resumeDocumentRepository,
        IResumeParseRepository resumeParseRepository,
        IJobRepository jobRepository,
        ICareerNoteRepository careerNoteRepository,
        ResumeParseMapper resumeParseMapper,
        JobMatchMapper jobMatchMapper,
        IDataFilter dataFilter,
        IUnitOfWorkManager unitOfWorkManager
    )
    {
        _iResumeDocumentRepository = resumeDocumentRepository;
        _iResumeParseRepository = resumeParseRepository;
        _iJobRepository = jobRepository;
        _iCareerNoteRepository = careerNoteRepository;
        _resumeParseMapper = resumeParseMapper;
        _jobMatchMapper = jobMatchMapper;
        _iDataFilter = dataFilter;
        _iUnitOfWorkManager = unitOfWorkManager;
    }

    public async Task<IReadOnlyList<KnowledgeSource>> LoadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Runs in a background worker without a tenant: every query is scoped by the owner instead.
        using (_iDataFilter.Disable<IMultiTenant>())
        {
            using var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: false);
            var sources = new List<KnowledgeSource>();
            await AddResumesAsync(sources, userId, cancellationToken);
            await AddJobsAsync(sources, userId, cancellationToken);
            await AddNotesAsync(sources, userId, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return sources.Where(s => s.Passages.Count > 0).ToList();
        }
    }

    private async Task AddResumesAsync(List<KnowledgeSource> sources, Guid userId, CancellationToken cancellationToken)
    {
        var documents = await _iResumeDocumentRepository.GetOwnedListAsync(userId, 0, CareerAssistantConstants.MaxSearchedResumes, cancellationToken);
        foreach (var document in documents)
        {
            var parse = (await _iResumeParseRepository.GetOwnedListByDocumentAsync(document.Id, userId, cancellationToken))
                .FirstOrDefault(p => p.Status == ResumeParseStatus.Approved);
            var resume = _resumeParseMapper.DeserializeResult(parse?.ParsedResultJson);
            if (resume is null)
            {
                continue;
            }

            sources.Add(new KnowledgeSource(
                AssistantSourceType.Resume,
                document.Id,
                EmbeddingSourceType.Resume,
                Label(document.FileName),
                BuildResumePassages(resume)));
        }
    }

    /// <summary>
    /// The passages job matching embeds (so their vectors are shared) plus the skill and language lists, which only
    /// the assistant needs.
    /// </summary>
    private IReadOnlyList<KnowledgePassage> BuildResumePassages(ParsedResumeDto resume)
    {
        var passages = MatchPassageBuilder.Build(_jobMatchMapper.ToCandidate(resume, null))
            .Select(p => new KnowledgePassage(p.ContentHash, Label(p.Label is null ? ResumeTitle : ResumeTitle + Separator + p.Label), p.Text))
            .ToList();

        var lists = new List<string>();
        var skills = resume.Skills.Select(s => s.Name?.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToList();
        if (skills.Count > 0)
        {
            lists.Add(SkillsPrefix + string.Join(", ", skills));
        }

        var languages = resume.Languages
            .Where(l => !string.IsNullOrWhiteSpace(l.Name))
            .Select(l => string.IsNullOrWhiteSpace(l.Level) ? l.Name!.Trim() : $"{l.Name!.Trim()} ({l.Level.Trim()})")
            .ToList();
        if (languages.Count > 0)
        {
            lists.Add(LanguagesPrefix + string.Join(", ", languages));
        }

        passages.AddRange(ToPassages(ResumeTitle, MatchPassageBuilder.BuildText(null, null, lists)));
        return passages.DistinctBy(p => p.ContentHash).ToList();
    }

    private async Task AddJobsAsync(List<KnowledgeSource> sources, Guid userId, CancellationToken cancellationToken)
    {
        var jobs = await _iJobRepository.GetPersonalListAsync(userId, 0, CareerAssistantConstants.MaxSearchedJobs, cancellationToken);
        foreach (var job in jobs)
        {
            var label = Label(job.Title + Separator + job.CompanyName);
            var required = JsonListSerializer.Deserialize<string>(job.RequiredSkillsJson);
            var preferred = JsonListSerializer.Deserialize<string>(job.PreferredSkillsJson);
            var lists = new List<string>();
            if (required.Count > 0)
            {
                lists.Add(RequiredPrefix + string.Join(", ", required));
            }

            if (preferred.Count > 0)
            {
                lists.Add(PreferredPrefix + string.Join(", ", preferred));
            }

            sources.Add(new KnowledgeSource(
                AssistantSourceType.Job,
                job.Id,
                EmbeddingSourceType.JobPosting,
                label,
                ToPassages(label, MatchPassageBuilder.BuildText(label, job.Description, lists))));
        }
    }

    private async Task AddNotesAsync(List<KnowledgeSource> sources, Guid userId, CancellationToken cancellationToken)
    {
        var notes = await _iCareerNoteRepository.GetOwnedListAsync(userId, null, null, 0, CareerAssistantConstants.MaxSearchedNotes, cancellationToken);
        foreach (var note in notes)
        {
            var label = Label(note.Title);
            sources.Add(new KnowledgeSource(
                AssistantSourceType.Note,
                note.Id,
                EmbeddingSourceType.CareerNote,
                label,
                ToPassages(label, MatchPassageBuilder.BuildText(note.Title, note.Content))));
        }
    }

    private static IReadOnlyList<KnowledgePassage> ToPassages(string title, IReadOnlyList<string> texts)
    {
        return texts.Select(t => new KnowledgePassage(ContentHasher.Hash(t), Label(PersonalDataMasker.Mask(title)), t)).ToList();
    }

    private static string Label(string value)
    {
        var trimmed = value.Trim();
        return trimmed.Length <= CareerAssistantConstants.LabelMaxLength ? trimmed : trimmed[..CareerAssistantConstants.LabelMaxLength].TrimEnd();
    }
}
