using CustomRichText.Features.Utilities.CustomRichText;
using CustomRichText.Shared.Database;

namespace CustomRichText;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<CustomRichTextDatabase>();

        #endregion

        #region CustomRichText workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<CustomRichText.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<CustomRichText.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<CustomRichTextForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<CustomRichTextShowCustomRichTextService>();

        services.AddTransient<CustomRichTextTask>();

        services.AddTransient<CustomRichTextExecuteCustomRichTextService>();

        #endregion

        return services;
    }
}
