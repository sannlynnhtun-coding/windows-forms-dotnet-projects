using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public static class ShowPracticeSetupRegistration
{
    public static IServiceCollection AddShowPracticeSetupFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<PracticeSetupShowPracticeSetupService>();

        return services;

        #endregion
    }
}
