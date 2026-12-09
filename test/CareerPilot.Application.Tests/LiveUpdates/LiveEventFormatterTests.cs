using System;
using CareerPilot.Controllers.LiveUpdates;
using CareerPilot.Enums;
using Shouldly;
using Xunit;

namespace CareerPilot.LiveUpdates;

public class LiveEventFormatterTests
{
    [Fact]
    public void Formatter_writes_one_sse_event_with_camel_case_data()
    {
        var subjectId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var text = LiveEventFormatter.Format(new LiveEventDto(LiveEventKind.InterviewQuestions, subjectId, "Analist", true, null, null, false));

        text.ShouldBe("event: work-finished\ndata: {\"kind\":3,\"subjectId\":\"11111111-1111-1111-1111-111111111111\",\"subject\":\"Analist\",\"succeeded\":true,\"failureCode\":null,\"tenantId\":null,\"inProgress\":false}\n\n");
        LiveEventFormatter.Heartbeat.ShouldBe(": ping\n\n");
    }

    [Fact]
    public void A_replaced_connection_is_told_not_to_reconnect()
    {
        LiveEventFormatter.Replaced.ShouldBe("event: replaced\ndata: {}\n\n");
    }
}
