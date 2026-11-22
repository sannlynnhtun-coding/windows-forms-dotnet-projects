using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public static class SavePracticeBarcodeRegistration
{
    public static IServiceCollection AddSavePracticeBarcodeFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<CatalogMaintenanceSavePracticeBarcodeService>();

        return services;

        #endregion
    }
}
