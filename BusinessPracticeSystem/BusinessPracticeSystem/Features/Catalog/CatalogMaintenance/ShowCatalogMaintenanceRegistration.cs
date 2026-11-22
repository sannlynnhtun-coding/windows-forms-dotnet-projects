using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public static class ShowCatalogMaintenanceRegistration
{
    public static IServiceCollection AddShowCatalogMaintenanceFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<CatalogMaintenanceShowCatalogMaintenanceService>();

        return services;

        #endregion
    }
}
