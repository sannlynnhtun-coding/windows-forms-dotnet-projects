using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public static class ResetPracticeWorkspaceRegistration
{
    public static IServiceCollection AddResetPracticeWorkspaceFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<PracticeSetupResetPracticeWorkspaceService>();

        return services;

        #endregion
    }
}
