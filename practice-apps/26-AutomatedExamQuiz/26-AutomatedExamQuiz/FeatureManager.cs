using AutomatedExamQuiz.Features.Education.AutomatedExamQuiz;
using AutomatedExamQuiz.Shared.Database;

namespace AutomatedExamQuiz;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<AutomatedExamQuizDatabase>();

        #endregion

        #region AutomatedExamQuiz workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<AutomatedExamQuizForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<AutomatedExamQuizShowAutomatedExamQuizService>();
        services.AddTransient<AutomatedExamQuizTask>();
        services.AddTransient<AutomatedExamQuizExecuteAutomatedExamQuizService>();

        #endregion

        return services;
    }
}
