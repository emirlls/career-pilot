using System;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.CareerAssistant;
using CareerPilot.Dtos.CareerNotes;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Enums;
using FluentValidation;
using Shouldly;
using Xunit;

namespace CareerPilot.Validations;

public class CareerValidatorTests : CareerPilotApplicationTestBase
{
    private async Task<bool> IsValidAsync<T>(T input)
    {
        return (await GetRequiredService<IValidator<T>>().ValidateAsync(input)).IsValid;
    }

    [Fact]
    public async Task Notes_need_a_title_and_content_within_limits()
    {
        (await IsValidAsync(new CareerNoteSaveDto("Başlık", "İçerik", null))).ShouldBeTrue();
        (await IsValidAsync(new CareerNoteSaveDto(" ", "İçerik", null))).ShouldBeFalse();
        (await IsValidAsync(new CareerNoteSaveDto("Başlık", new string('x', CareerNoteConstants.ContentMaxLength + 1), null))).ShouldBeFalse();
        (await IsValidAsync(new CareerNoteSaveDto("Başlık", "İçerik", Guid.Empty))).ShouldBeFalse();
    }

    [Fact]
    public async Task Questions_and_their_history_are_limited()
    {
        var turn = new CareerAssistantMessageDto(AiChatRole.User, "Merhaba");
        var tooLong = new string('x', CareerAssistantConstants.QuestionMaxLength + 1);

        (await IsValidAsync(new CareerAssistantQuestionDto("Soru?", [turn]))).ShouldBeTrue();
        (await IsValidAsync(new CareerAssistantQuestionDto(" ", null))).ShouldBeFalse();
        (await IsValidAsync(new CareerAssistantQuestionDto(tooLong, null))).ShouldBeFalse();
        (await IsValidAsync(new CareerAssistantQuestionDto("Soru?", Enumerable.Repeat(turn, CareerAssistantConstants.MaxHistoryMessages + 1).ToList()))).ShouldBeFalse();
        (await IsValidAsync(new CareerAssistantQuestionDto("Soru?", [new CareerAssistantMessageDto(AiChatRole.User, " ")]))).ShouldBeFalse();
        (await IsValidAsync(new CareerAssistantQuestionDto("Soru?", [new CareerAssistantMessageDto((AiChatRole)9, "x")]))).ShouldBeFalse();
    }

    [Fact]
    public async Task A_practice_needs_a_role_bounded_requirements_and_a_question_count_in_range()
    {
        (await IsValidAsync(new InterviewPracticeCreateDto("Analist", null, null, null))).ShouldBeTrue();
        (await IsValidAsync(new InterviewPracticeCreateDto("Analist", ["SQL", "Power BI"], 5, InterviewLanguage.English))).ShouldBeTrue();
        (await IsValidAsync(new InterviewPracticeCreateDto(" ", null, null, null))).ShouldBeFalse();
        (await IsValidAsync(new InterviewPracticeCreateDto("Analist", null, InterviewPracticeConstants.MaxQuestionCount + 1, null))).ShouldBeFalse();
        (await IsValidAsync(new InterviewPracticeCreateDto("Analist", null, null, (InterviewLanguage)7))).ShouldBeFalse();
        (await IsValidAsync(new InterviewPracticeCreateDto("Analist", [new string('x', InterviewPracticeConstants.RequirementMaxLength + 1)], null, null)))
            .ShouldBeFalse();
        (await IsValidAsync(new InterviewPracticeCreateDto("Analist", Enumerable.Repeat("SQL", InterviewPracticeConstants.MaxRequirements + 1).ToList(), null, null)))
            .ShouldBeFalse();
    }

    [Fact]
    public async Task Answers_must_be_written_and_not_too_long()
    {
        (await IsValidAsync(new InterviewAnswerDto("Yanıt"))).ShouldBeTrue();
        (await IsValidAsync(new InterviewAnswerDto(" "))).ShouldBeFalse();
        (await IsValidAsync(new InterviewAnswerDto(new string('x', InterviewPracticeConstants.AnswerMaxLength + 1)))).ShouldBeFalse();
    }
}
