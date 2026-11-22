using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Home.CollectionHome;

public static class ShowCollectionHomeRegistration
{
    public static IServiceCollection AddShowCollectionHomeFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<CollectionHomeShowCollectionHomeService>();

        return services;

        #endregion
    }
}
