using EcommerceFulfillment.Features.Business.EcommerceFulfillment;
using EcommerceFulfillment.Shared.Database;

namespace EcommerceFulfillment;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<EcommerceFulfillmentDatabase>();

        #endregion

        #region EcommerceFulfillment workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<EcommerceFulfillment.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<EcommerceFulfillment.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<EcommerceFulfillmentForm>();

        services.AddTransient<PackingSlipsForm>();

        services.AddTransient<EcommerceFulfillmentShowEcommerceFulfillmentService>();

        services.AddTransient<EcommerceFulfillmentTask>();

        services.AddTransient<EcommerceFulfillmentExecuteEcommerceFulfillmentService>();

        #endregion

        return services;
    }
}
