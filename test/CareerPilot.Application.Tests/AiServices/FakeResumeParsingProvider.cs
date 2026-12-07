using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Dtos.Documents;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.AiServices;

/// <summary>Answers with queued results, or with <see cref="DefaultResume"/> when nothing is queued.</summary>
public class FakeResumeParsingProvider : IResumeParsingProvider, ISingletonDependency
{
    public const string ModelName = "fake-model";
    public const string PromptVersion = "resume-parse-test";
    public const string ExtractedText = "Ayşe Yılmaz\nBackend Developer\nİstanbul\nC#, PostgreSQL";

    public static readonly ParsedResumeDto DefaultResume = new(
        "Ayşe Yılmaz",
        "Backend Developer",
        "Altı yıllık .NET deneyimi.",
        "İstanbul",
        [new ResumeExperienceDto("Acme", "Backend Developer", "2020-01", null, true, null, ["C#"], "Backend Developer")],
        [new ResumeEducationDto("Boğaziçi Üniversitesi", "Lisans", "Bilgisayar Mühendisliği", "2014", "2018", null)],
        [new ResumeSkillDto("C#", "technical", "C#", 0.9), new ResumeSkillDto("PostgreSQL", "technical", "PostgreSQL", 0.8)],
        [new ResumeLanguageDto("İngilizce", "B2", null)],
        []);

    private readonly ConcurrentQueue<ResumeParsingResult> _results = new();

    public string? LastFileName { get; private set; }

    public string? LastContentType { get; private set; }

    public void Enqueue(ResumeParsingResult result) => _results.Enqueue(result);

    public async Task<ResumeParsingResult> ParseAsync(
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken = default
    )
    {
        LastFileName = fileName;
        LastContentType = contentType;
        await content.CopyToAsync(Stream.Null, cancellationToken);

        return _results.TryDequeue(out var result)
            ? result
            : ResumeParsingResult.Success(ModelName, PromptVersion, ExtractedText, DefaultResume);
    }
}
