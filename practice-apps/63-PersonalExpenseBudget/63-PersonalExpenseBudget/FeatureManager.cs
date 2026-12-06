using PersonalExpenseBudget.Features.Enterprise.PersonalExpenseBudget;
using PersonalExpenseBudget.Shared.Database;

namespace PersonalExpenseBudget;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<PersonalExpenseBudgetDatabase>();

        #endregion

        #region PersonalExpenseBudget workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<PersonalExpenseBudget.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<PersonalExpenseBudget.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<PersonalExpenseBudgetForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<PersonalExpenseBudgetShowPersonalExpenseBudgetService>();

        services.AddTransient<PersonalExpenseBudgetTask>();

        services.AddTransient<PersonalExpenseBudgetExecutePersonalExpenseBudgetService>();

        #endregion

        return services;
    }
}
