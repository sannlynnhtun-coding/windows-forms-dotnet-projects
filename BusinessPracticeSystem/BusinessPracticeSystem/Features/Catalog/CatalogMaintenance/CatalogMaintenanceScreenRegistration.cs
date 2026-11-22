using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public static class CatalogMaintenanceScreenRegistration
{
    public static IServiceCollection AddCatalogMaintenanceScreen(this IServiceCollection services)
    {
        #region Register this workflow starting screen

        services.AddTransient<CatalogMaintenanceForm>();

        return services;

        #endregion
    }
}
