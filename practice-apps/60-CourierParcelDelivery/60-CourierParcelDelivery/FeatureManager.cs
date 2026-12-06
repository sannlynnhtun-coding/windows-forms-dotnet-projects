using CourierParcelDelivery.Features.Hospitality.CourierParcelDelivery;
using CourierParcelDelivery.Shared.Database;

namespace CourierParcelDelivery;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<CourierParcelDeliveryDatabase>();

        #endregion

        #region CourierParcelDelivery workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<CourierParcelDelivery.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<CourierParcelDelivery.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<CourierParcelDeliveryForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<CourierParcelDeliveryShowCourierParcelDeliveryService>();

        services.AddTransient<CourierParcelDeliveryTask>();

        services.AddTransient<CourierParcelDeliveryExecuteCourierParcelDeliveryService>();

        #endregion

        return services;
    }
}
