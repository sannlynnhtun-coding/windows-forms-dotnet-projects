using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public static class PracticeSetupScreenRegistration
{
    public static IServiceCollection AddPracticeSetupScreen(this IServiceCollection services)
    {
        #region Register this workflow starting screen

        services.AddTransient<PracticeSetupForm>();

        return services;

        #endregion
    }
}
