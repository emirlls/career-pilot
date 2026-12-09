using System;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Enums;
using CareerPilot.LiveUpdates;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Notifications;

public class NotificationTests : CareerPilotApplicationTestBase
{
    private async Task<InterviewPracticeDto> FinishedPracticeAsync(string role = "Veri Analisti")
    {
        await AcceptAllConsentsAsync();
        var practice = await InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto(role, null, null, null));
        await AiTaskProcessor.ProcessNextAsync();
        return practice;
    }

    [Fact]
    public async Task A_finished_task_becomes_an_unread_notification()
    {
        var practice = await FinishedPracticeAsync();

        var notification = (await NotificationAppService.GetListAsync()).Items.ShouldHaveSingleItem();
        notification.Kind.ShouldBe(LiveEventKind.InterviewQuestions);
        notification.SubjectId.ShouldBe(practice.Id);
        notification.Subject.ShouldBe("Veri Analisti");
        notification.Succeeded.ShouldBeTrue();
        notification.IsRead.ShouldBeFalse();
        (await NotificationAppService.GetUnreadCountAsync()).ShouldBe(1);
    }

    [Fact]
    public async Task Assistant_answers_are_not_notified()
    {
        await AcceptAllConsentsAsync();
        await AiTaskAppService.CreateChatAsync(new AiChatTaskCreateDto([new AiChatMessageDto(AiChatRole.User, "Merhaba")], null));

        await AiTaskProcessor.ProcessNextAsync();

        (await NotificationAppService.GetListAsync()).Items.ShouldBeEmpty();
    }

    [Fact]
    public async Task Notifications_belong_to_their_user()
    {
        await FinishedPracticeAsync();
        var notification = (await NotificationAppService.GetListAsync()).Items[0];

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            (await NotificationAppService.GetListAsync()).Items.ShouldBeEmpty();
            (await NotificationAppService.GetUnreadCountAsync()).ShouldBe(0);
            (await Should.ThrowAsync<BusinessException>(NotificationAppService.MarkReadAsync(notification.Id)))
                .Code.ShouldBe(ExceptionCodes.Notification.NotFound);
        });
    }

    [Fact]
    public async Task Marking_read_lowers_the_unread_count()
    {
        await FinishedPracticeAsync("Rol 1");
        await FinishedPracticeAsync("Rol 2");
        await FinishedPracticeAsync("Rol 3");
        var newest = (await NotificationAppService.GetListAsync()).Items[0];
        newest.Subject.ShouldBe("Rol 3");

        await NotificationAppService.MarkReadAsync(newest.Id);
        await NotificationAppService.MarkReadAsync(newest.Id);
        (await NotificationAppService.GetUnreadCountAsync()).ShouldBe(2);

        await NotificationAppService.MarkAllReadAsync();
        (await NotificationAppService.GetUnreadCountAsync()).ShouldBe(0);
        (await NotificationAppService.GetListAsync()).Items.ShouldAllBe(n => n.IsRead);
    }

    [Fact]
    public async Task Old_notifications_are_removed()
    {
        await FinishedPracticeAsync();
        Clock.Advance(TimeSpan.FromDays(NotificationConstants.RetentionDays + 1));

        await GetRequiredService<NotificationCleaner>().DeleteExpiredAsync();

        (await NotificationAppService.GetListAsync()).Items.ShouldBeEmpty();
    }
}
