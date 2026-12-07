using CareerPilot.Entities.Companies;
using CareerPilot.Enums.Companies;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Domain.Tests.Companies;

public sealed class CompanyInvitationTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static CompanyInvitation Create(DateTime? expiresAt = null) => new(
        Guid.NewGuid(), Guid.NewGuid(), "owner@example.test", new string('A', 64),
        CompanyRole.Owner, expiresAt ?? Now.AddHours(24), Now);

    [Fact]
    public void Accept_normalizes_email_and_records_member()
    {
        var userId = Guid.NewGuid();
        var invitation = Create();

        invitation.Accept(userId, "OWNER@example.test", Now);

        Assert.Equal(userId, invitation.AcceptedByUserId);
        Assert.Equal(Now, invitation.AcceptedAt);
        Assert.False(invitation.IsUsableAt(Now));
    }

    [Fact]
    public void Accept_rejects_different_email()
    {
        var invitation = Create();

        Assert.Throws<BusinessException>(() => invitation.Accept(Guid.NewGuid(), "other@example.test", Now));
    }

    [Fact]
    public void Expired_invitation_cannot_be_accepted()
    {
        var invitation = Create(Now.AddMinutes(1));

        Assert.Throws<BusinessException>(() => invitation.Accept(Guid.NewGuid(), "owner@example.test", Now.AddMinutes(2)));
    }

    [Fact]
    public void Revoked_invitation_cannot_be_accepted()
    {
        var invitation = Create();
        invitation.Revoke();

        Assert.Throws<BusinessException>(() => invitation.Accept(Guid.NewGuid(), "owner@example.test", Now));
    }
}
