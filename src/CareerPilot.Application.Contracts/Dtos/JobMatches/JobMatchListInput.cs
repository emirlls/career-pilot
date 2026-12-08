using System;
using CareerPilot.Dtos.Common;

namespace CareerPilot.Dtos.JobMatches;

public class JobMatchListInput : PagedListInput
{
    public Guid? JobId { get; set; }

    public Guid? ResumeDocumentId { get; set; }
}
