using System;
using CareerPilot.Dtos.Common;

namespace CareerPilot.Dtos.InterviewPractices;

public class InterviewPracticeListInput : PagedListInput
{
    public Guid? JobId { get; set; }
}
