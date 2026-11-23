using BusinessPracticeSystem.Shared.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public static class StationeryStockScreenRegistration
{
    public static IServiceCollection AddStationeryStockScreen(this IServiceCollection services)
    {
        #region Register this workflow starting screen

        services.AddTransient<StationeryStockForm>();

        services.AddSingleton(
            new TitleScreenRoute(
            14,
            provider => provider.GetRequiredService<StationeryStockForm>()));

        return services;

        #endregion
    }
}
