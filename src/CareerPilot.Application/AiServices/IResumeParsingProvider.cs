using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;

namespace CareerPilot.AiServices;

public interface IResumeParsingProvider
{
    Task<ResumeParsingResult> ParseAsync(
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken = default
    );
}
