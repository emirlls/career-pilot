using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;

namespace CareerPilot.AiServices;

public interface IResumeParsingProvider
{
    /// <summary>The whole resume in one request.</summary>
    Task<ResumeParsingResult> ParseAsync(
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The first stage: the extracted text and the overview (name, headline, skills, languages, certifications),
    /// without experiences and education.
    /// </summary>
    Task<ResumeParsingResult> ParseOverviewAsync(
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken = default
    );

    /// <summary>The second stage: experiences and education, read from the text the first stage extracted.</summary>
    Task<ResumeHistoryResult> ParseHistoryAsync(string extractedText, CancellationToken cancellationToken = default);
}
