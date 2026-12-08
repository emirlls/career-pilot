using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.Extensions;
using CareerPilot.Permissions.IndividualProfiles;
using CareerPilot.Profiles.IndividualProfiles;
using CareerPilot.Repositories.IndividualProfiles;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Users;

namespace CareerPilot.Services.IndividualProfiles;

[Authorize]
public class IndividualProfileAppService : CareerPilotAppService, IIndividualProfileAppService
{
    private readonly IIndividualProfileRepository _iIndividualProfileRepository;
    private readonly IndividualProfileMapper _individualProfileMapper;

    public IndividualProfileAppService(
        IIndividualProfileRepository individualProfileRepository,
        IndividualProfileMapper individualProfileMapper
    )
    {
        _iIndividualProfileRepository = individualProfileRepository;
        _individualProfileMapper = individualProfileMapper;
    }

    [Authorize(IndividualProfilePermissions.Default)]
    public async Task<IndividualProfileDto> GetMineAsync(CancellationToken cancellationToken = default)
    {
        return _individualProfileMapper.ToDto(await GetMineWithDetailsAsync(cancellationToken));
    }

    [Authorize(IndividualProfilePermissions.Update)]
    public async Task<IndividualProfileDto> UpdateMineAsync(IndividualProfileUpdateDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var profile = await _iIndividualProfileRepository.FindByUserIdAsync(userId, includeDetails: true, cancellationToken);
        var isNew = profile is null;
        profile ??= new IndividualProfile(GuidGenerator.Create(), userId, input.FirstName, input.LastName);

        profile.Update(
            input.FirstName,
            input.LastName,
            input.Headline,
            input.Location,
            input.Summary,
            input.CareerGoal
        );

        if (isNew)
        {
            await _iIndividualProfileRepository.InsertAsync(profile, autoSave: true, cancellationToken);
        }
        else
        {
            await _iIndividualProfileRepository.UpdateAsync(profile, autoSave: true, cancellationToken);
        }

        return _individualProfileMapper.ToDto(profile);
    }

    [Authorize(IndividualProfilePermissions.Update)]
    public async Task<IndividualProfileDto> UpdateMyDetailsAsync(
        IndividualProfileDetailsUpdateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var profile = await GetMineWithDetailsAsync(cancellationToken);

        profile.ReplaceDetails(GuidGenerator, _individualProfileMapper.ToDetailsData(input));
        profile.UpdatePreferences(
            JsonListSerializer.SerializeTexts(input.TargetPositions),
            JsonListSerializer.SerializeTexts(input.PreferredLocations),
            JsonListSerializer.SerializeEnums(input.WorkModes),
            JsonListSerializer.SerializeEnums(input.EmploymentTypes)
        );
        await _iIndividualProfileRepository.UpdateAsync(profile, autoSave: true, cancellationToken);

        return _individualProfileMapper.ToDto(profile);
    }

    private async Task<IndividualProfile> GetMineWithDetailsAsync(CancellationToken cancellationToken)
    {
        return await _iIndividualProfileRepository.FindByUserIdAsync(CurrentUser.GetId(), includeDetails: true, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.IndividualProfile.NotFound);
    }
}
