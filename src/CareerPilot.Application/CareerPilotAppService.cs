using CareerPilot.Localization;
using Volo.Abp.Application.Services;

namespace CareerPilot;

public abstract class CareerPilotAppService : ApplicationService
{
    protected CareerPilotAppService()
    {
        LocalizationResource = typeof(CareerPilotResource);
        ObjectMapperContext = typeof(CareerPilotApplicationModule);
    }
}
