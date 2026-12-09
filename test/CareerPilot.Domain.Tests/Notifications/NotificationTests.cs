using System;
using CareerPilot.Constants;
using CareerPilot.Entities.Notifications;
using CareerPilot.Enums;
using Shouldly;
using Xunit;

namespace CareerPilot.Notifications;

public class NotificationTests
{
    [Fact]
    public void An_overlong_failure_code_is_shortened_instead_of_failing_the_finished_work()
    {
        var failureCode = new string('x', NotificationConstants.FailureCodeMaxLength + 10);

        var notification = new Notification(Guid.NewGuid(), null, Guid.NewGuid(), LiveEventKind.JobMatch, Guid.NewGuid(), "Backend", false, failureCode);

        notification.FailureCode!.Length.ShouldBe(NotificationConstants.FailureCodeMaxLength);
    }
}
