using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using Microsoft.AspNetCore.Identity;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Identity;

public class IdentityUserAccountService : IUserAccountService, ITransientDependency
{
    private readonly IdentityUserManager _identityUserManager;
    private readonly IDataFilter _dataFilter;

    public IdentityUserAccountService(IdentityUserManager identityUserManager, IDataFilter dataFilter)
    {
        _identityUserManager = identityUserManager;
        _dataFilter = dataFilter;
    }

    public async Task DeactivateAsync(Guid userId, bool removePersonalDetails, CancellationToken cancellationToken = default)
    {
        // Platform users are global; the call may come with a company tenant selected.
        using (_dataFilter.Disable<IMultiTenant>())
        {
            var user = await _identityUserManager.FindByIdAsync(userId.ToString())
                       ?? throw new BusinessException(ExceptionCodes.MyAccount.UserNotFound);

            user.SetIsActive(false);
            if (removePersonalDetails)
            {
                user.Name = null;
                user.Surname = null;
                user.SetPhoneNumber(null, confirmed: false);
            }

            (await _identityUserManager.UpdateAsync(user)).CheckErrors();
            (await _identityUserManager.UpdateSecurityStampAsync(user)).CheckErrors();
        }
    }

    public async Task ActivateAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        using (_dataFilter.Disable<IMultiTenant>())
        {
            var user = await _identityUserManager.FindByIdAsync(userId.ToString())
                       ?? throw new BusinessException(ExceptionCodes.MyAccount.UserNotFound);

            user.SetIsActive(true);
            (await _identityUserManager.UpdateAsync(user)).CheckErrors();
        }
    }
}
