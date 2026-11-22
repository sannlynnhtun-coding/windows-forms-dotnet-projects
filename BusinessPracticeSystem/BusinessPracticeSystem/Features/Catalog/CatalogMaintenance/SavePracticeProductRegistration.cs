using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public static class SavePracticeProductRegistration
{
    public static IServiceCollection AddSavePracticeProductFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<CatalogMaintenanceSavePracticeProductService>();

        return services;

        #endregion
    }
}
