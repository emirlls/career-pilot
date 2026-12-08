using CareerPilot.Models.Companies;

namespace CareerPilot.Security;

public interface ICompanyInvitationTokenGenerator
{
    GeneratedInvitationToken Generate();

    string Hash(string value);
}
