using ApartmentTenantRent.Features.Hospitality.ApartmentTenantRent;
using ApartmentTenantRent.Shared.Database;

namespace ApartmentTenantRent;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ApartmentTenantRentDatabase>();

        #endregion

        #region ApartmentTenantRent workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<ApartmentTenantRent.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<ApartmentTenantRent.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<ApartmentTenantRentForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<ApartmentTenantRentShowApartmentTenantRentService>();

        services.AddTransient<ApartmentTenantRentTask>();

        services.AddTransient<ApartmentTenantRentExecuteApartmentTenantRentService>();

        #endregion

        return services;
    }
}
