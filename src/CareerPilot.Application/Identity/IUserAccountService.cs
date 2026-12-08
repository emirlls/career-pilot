using System;
using System.Threading;
using System.Threading.Tasks;

namespace CareerPilot.Identity;

/// <summary>The identity side of closing an account, kept behind an interface so the module does not depend on how users are stored.</summary>
public interface IUserAccountService
{
    /// <summary>
    /// Blocks sign-in and invalidates the user's security stamp. With <paramref name="removePersonalDetails"/> the name,
    /// surname and phone number are cleared as well; the user name and e-mail stay as the account's identity.
    /// </summary>
    Task DeactivateAsync(Guid userId, bool removePersonalDetails, CancellationToken cancellationToken = default);

    /// <summary>Allows the user to sign in again.</summary>
    Task ActivateAsync(Guid userId, CancellationToken cancellationToken = default);
}
