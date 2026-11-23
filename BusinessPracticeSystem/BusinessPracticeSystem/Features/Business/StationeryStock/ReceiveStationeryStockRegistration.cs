using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public static class ReceiveStationeryStockRegistration
{
    public static IServiceCollection AddReceiveStationeryStockFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<StationeryStockReceiveStationeryStockService>();

        return services;

        #endregion
    }
}
