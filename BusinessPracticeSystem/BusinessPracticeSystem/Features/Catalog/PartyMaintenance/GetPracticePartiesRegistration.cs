using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.PartyMaintenance;

public static class GetPracticePartiesRegistration
{
    public static IServiceCollection AddGetPracticePartiesFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<PartyMaintenanceGetPracticePartiesService>();

        return services;

        #endregion
    }
}
