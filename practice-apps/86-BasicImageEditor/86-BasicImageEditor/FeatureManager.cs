using BasicImageEditor.Features.Utilities.BasicImageEditor;
using BasicImageEditor.Shared.Database;

namespace BasicImageEditor;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<BasicImageEditorDatabase>();

        #endregion

        #region BasicImageEditor workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<BasicImageEditor.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<BasicImageEditor.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<BasicImageEditorForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<BasicImageEditorShowBasicImageEditorService>();

        services.AddTransient<BasicImageEditorTask>();

        services.AddTransient<BasicImageEditorExecuteBasicImageEditorService>();

        #endregion

        return services;
    }
}
