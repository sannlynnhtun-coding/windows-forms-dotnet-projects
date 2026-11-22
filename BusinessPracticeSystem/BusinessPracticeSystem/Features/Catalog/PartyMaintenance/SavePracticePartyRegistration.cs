using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.PartyMaintenance;

public static class SavePracticePartyRegistration
{
    public static IServiceCollection AddSavePracticePartyFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<PartyMaintenanceSavePracticePartyService>();

        return services;

        #endregion
    }
}
