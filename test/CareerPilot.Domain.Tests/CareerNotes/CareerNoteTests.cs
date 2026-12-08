using System;
using CareerPilot.Constants;
using CareerPilot.Entities.CareerNotes;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.CareerNotes;

public class CareerNoteTests
{
    [Fact]
    public void Title_and_content_are_trimmed_and_the_job_can_be_changed()
    {
        var jobId = Guid.NewGuid();
        var note = new CareerNote(Guid.NewGuid(), null, Guid.NewGuid(), jobId, " Mülakat ", " Kubernetes soruldu. ");

        note.Title.ShouldBe("Mülakat");
        note.Content.ShouldBe("Kubernetes soruldu.");
        note.JobId.ShouldBe(jobId);

        note.Update(null, "Plan", "Sertifika al.");
        note.JobId.ShouldBeNull();
        note.Title.ShouldBe("Plan");
    }

    [Theory]
    [InlineData(" ", "İçerik")]
    [InlineData("Başlık", " ")]
    public void Blank_titles_and_contents_are_rejected(string title, string content)
    {
        Should.Throw<BusinessException>(() => new CareerNote(Guid.NewGuid(), null, Guid.NewGuid(), null, title, content))
            .Code.ShouldBe(ExceptionCodes.CareerNote.InvalidInput);
    }

    [Fact]
    public void Too_long_texts_and_an_empty_job_id_are_rejected()
    {
        var note = new CareerNote(Guid.NewGuid(), null, Guid.NewGuid(), null, "Başlık", "İçerik");

        Should.Throw<BusinessException>(() => note.Update(null, new string('x', CareerNoteConstants.TitleMaxLength + 1), "İçerik"));
        Should.Throw<BusinessException>(() => note.Update(null, "Başlık", new string('x', CareerNoteConstants.ContentMaxLength + 1)));
        Should.Throw<BusinessException>(() => note.Update(Guid.Empty, "Başlık", "İçerik"));
    }
}
