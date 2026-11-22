using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.PartyMaintenance;

public static class PartyMaintenanceScreenRegistration
{
    public static IServiceCollection AddPartyMaintenanceScreen(this IServiceCollection services)
    {
        #region Register this workflow starting screen

        services.AddTransient<PartyMaintenanceForm>();

        return services;

        #endregion
    }
}
