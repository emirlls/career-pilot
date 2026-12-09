using System;
using System.Threading.Tasks;
using CareerPilot.Enums;
using CareerPilot.Managers.Companies;
using Shouldly;
using Xunit;

namespace CareerPilot.Companies;

/// <summary>An invitation mails its link to the invited address, so nobody has to pass the link on by hand.</summary>
public class CompanyInvitationIssuerTests : CareerPilotApplicationTestBase
{
    private static readonly Guid Company = Guid.Parse("c0000000-0000-0000-0000-00000000000a");

    private CompanyInvitationIssuer Issuer => GetRequiredService<CompanyInvitationIssuer>();
    private FakeCompanyInvitationMailer Mailer => GetRequiredService<FakeCompanyInvitationMailer>();

    [Fact]
    public async Task A_new_invitation_mails_its_link_to_the_invited_address()
    {
        var invitation = await WithUnitOfWorkAsync(() =>
            Issuer.IssueAsync(Company, "Leylek Teknoloji", "owner@example.com", CompanyRole.Owner, validityHours: 72));

        invitation.EmailSent.ShouldBe(true);
        var mail = Mailer.Sent.ShouldHaveSingleItem();
        mail.Email.ShouldBe("owner@example.com");
        mail.CompanyName.ShouldBe("Leylek Teknoloji");
        mail.Role.ShouldBe(CompanyRole.Owner);
        mail.Token.ShouldBe(invitation.Token);
        mail.ExpiresAt.ShouldBe(invitation.ExpiresAt);
    }

    [Fact]
    public async Task The_invitation_stands_when_its_mail_cannot_be_sent()
    {
        Mailer.Failure = new InvalidOperationException("SMTP is down");

        var invitation = await WithUnitOfWorkAsync(() =>
            Issuer.IssueAsync(Company, "Leylek Teknoloji", "owner@example.com", CompanyRole.Owner, validityHours: null));

        invitation.EmailSent.ShouldBe(false);
        invitation.Token.ShouldNotBeNullOrEmpty();
        var stored = await WithUnitOfWorkAsync(() => GetRequiredService<CompanyInvitationManager>().GetByTokenAsync(invitation.Token!));
        stored.Id.ShouldBe(invitation.Id);
    }

    [Fact]
    public async Task A_mail_the_quota_refuses_is_reported_as_not_sent()
    {
        Mailer.Accepts = false;

        var invitation = await WithUnitOfWorkAsync(() =>
            Issuer.IssueAsync(Company, null, "member@example.com", CompanyRole.Recruiter, validityHours: 24));

        invitation.EmailSent.ShouldBe(false);
        Mailer.Sent.ShouldBeEmpty();
    }
}
