using FlappyBird.Features.Games.FlappyBird;
using FlappyBird.Shared.Database;

namespace FlappyBird;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<FlappyBirdDatabase>();

        #endregion

        #region FlappyBird workflow

        services.AddTransient<FlappyBirdForm>();
        services.AddTransient<FlappyBirdShowFlappyBirdService>();
        services.AddTransient<FlappyBirdTask>();
        services.AddTransient<FlappyBirdExecuteFlappyBirdService>();

        #endregion

        return services;
    }
}
