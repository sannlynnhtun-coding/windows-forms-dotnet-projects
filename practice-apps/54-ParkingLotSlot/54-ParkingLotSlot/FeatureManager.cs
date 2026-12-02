using ParkingLotSlot.Features.Hospitality.ParkingLotSlot;
using ParkingLotSlot.Shared.Database;

namespace ParkingLotSlot;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ParkingLotSlotDatabase>();

        #endregion

        #region ParkingLotSlot workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<ParkingLotSlotForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<ParkingLotSlotShowParkingLotSlotService>();
        services.AddTransient<ParkingLotSlotTask>();
        services.AddTransient<ParkingLotSlotExecuteParkingLotSlotService>();

        #endregion

        return services;
    }
}
