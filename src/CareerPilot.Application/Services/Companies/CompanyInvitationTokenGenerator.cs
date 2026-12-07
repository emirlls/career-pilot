using System.Security.Cryptography;
using System.Text;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Services.Companies;

public sealed record GeneratedInvitationToken(string Value, string Hash);

public interface ICompanyInvitationTokenGenerator
{
    GeneratedInvitationToken Generate();
    string Hash(string value);
}

public sealed class CompanyInvitationTokenGenerator : ICompanyInvitationTokenGenerator, ITransientDependency
{
    public GeneratedInvitationToken Generate()
    {
        var value = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        return new GeneratedInvitationToken(value, Hash(value));
    }

    public string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
