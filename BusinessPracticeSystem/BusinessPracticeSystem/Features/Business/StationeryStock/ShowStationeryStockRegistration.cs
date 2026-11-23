using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public static class ShowStationeryStockRegistration
{
    public static IServiceCollection AddShowStationeryStockFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<StationeryStockShowStationeryStockService>();

        return services;

        #endregion
    }
}
