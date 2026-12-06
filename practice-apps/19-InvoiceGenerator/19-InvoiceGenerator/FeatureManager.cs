using InvoiceGenerator.Features.Business.InvoiceGenerator;
using InvoiceGenerator.Shared.Database;

namespace InvoiceGenerator;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<InvoiceGeneratorDatabase>();

        #endregion

        #region InvoiceGenerator workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<InvoiceGenerator.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<InvoiceGenerator.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<InvoiceGeneratorForm>();

        services.AddTransient<InvoiceHistoryForm>();

        services.AddTransient<InvoiceGeneratorShowInvoiceGeneratorService>();

        services.AddTransient<InvoiceGeneratorTask>();

        services.AddTransient<InvoiceGeneratorExecuteInvoiceGeneratorService>();

        #endregion

        return services;
    }
}
