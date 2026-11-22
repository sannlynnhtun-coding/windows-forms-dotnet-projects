using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public static class GetPracticeProductsRegistration
{
    public static IServiceCollection AddGetPracticeProductsFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<CatalogMaintenanceGetPracticeProductsService>();

        return services;

        #endregion
    }
}
