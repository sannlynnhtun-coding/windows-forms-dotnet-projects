using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public static class GetStationeryLowStockRegistration
{
    public static IServiceCollection AddGetStationeryLowStockFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<StationeryStockGetStationeryLowStockService>();

        return services;

        #endregion
    }
}
