using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public static class CreatePracticeWorkspaceRegistration
{
    public static IServiceCollection AddCreatePracticeWorkspaceFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<PracticeSetupCreatePracticeWorkspaceService>();

        return services;

        #endregion
    }
}
