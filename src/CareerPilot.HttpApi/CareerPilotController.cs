using CareerPilot.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace CareerPilot;

public abstract class CareerPilotController : AbpControllerBase
{
    protected CareerPilotController()
    {
        LocalizationResource = typeof(CareerPilotResource);
    }
}
