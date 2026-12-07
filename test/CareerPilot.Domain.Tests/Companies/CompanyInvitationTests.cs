using System;
using CareerPilot.Constants;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Companies;

public class CompanyInvitationTests
{
    private static readonly DateTime Now = new(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);

    private static CompanyInvitation NewInvitation() => new(
        Guid.NewGuid(), Guid.NewGuid(), " Recruiter@Example.test ", new string('a', CompanyInvitationConstants.TokenHashLength),
        CompanyRole.Recruiter, Now.AddHours(24), Now);

    [Fact]
    public void The_invited_email_accepts_case_insensitively()
    {
        var invitation = NewInvitation();
        var userId = Guid.NewGuid();

        invitation.Accept(userId, "recruiter@example.TEST", Now.AddHours(1));

        invitation.AcceptedByUserId.ShouldBe(userId);
        invitation.IsUsableAt(Now.AddHours(2)).ShouldBeFalse();
    }

    [Fact]
    public void Another_email_cannot_accept()
    {
        var exception = Should.Throw<BusinessException>(() => NewInvitation().Accept(Guid.NewGuid(), "other@example.test", Now));

        exception.Code.ShouldBe(ExceptionCodes.CompanyInvitation.EmailMismatch);
    }

    [Fact]
    public void Expired_revoked_and_used_invitations_cannot_be_accepted()
    {
        var expired = NewInvitation();
        var revoked = NewInvitation();
        revoked.Revoke();
        var used = NewInvitation();
        used.Accept(Guid.NewGuid(), "recruiter@example.test", Now);

        Should.Throw<BusinessException>(() => expired.Accept(Guid.NewGuid(), "recruiter@example.test", Now.AddHours(24)))
            .Code.ShouldBe(ExceptionCodes.CompanyInvitation.Expired);
        Should.Throw<BusinessException>(() => revoked.Accept(Guid.NewGuid(), "recruiter@example.test", Now))
            .Code.ShouldBe(ExceptionCodes.CompanyInvitation.Revoked);
        Should.Throw<BusinessException>(() => used.Accept(Guid.NewGuid(), "recruiter@example.test", Now))
            .Code.ShouldBe(ExceptionCodes.CompanyInvitation.AlreadyAccepted);
    }

    [Fact]
    public void An_invitation_must_expire_in_the_future()
    {
        var exception = Should.Throw<BusinessException>(() => new CompanyInvitation(
            Guid.NewGuid(), Guid.NewGuid(), "a@example.test", new string('a', 64), CompanyRole.Owner, Now, Now));

        exception.Code.ShouldBe(ExceptionCodes.CompanyInvitation.InvalidExpiry);
    }
}
