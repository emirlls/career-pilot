using System;
using System.Security.Cryptography;
using System.Text;
using CareerPilot.Constants;
using CareerPilot.Models.Companies;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Security;

/// <summary>URL-safe random tokens; only their SHA-256 hash is persisted.</summary>
public class CompanyInvitationTokenGenerator : ICompanyInvitationTokenGenerator, ISingletonDependency
{
    public GeneratedInvitationToken Generate()
    {
        var value = Convert.ToBase64String(RandomNumberGenerator.GetBytes(CompanyInvitationConstants.TokenByteLength))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        return new GeneratedInvitationToken(value, Hash(value));
    }

    public string Hash(string value)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}
