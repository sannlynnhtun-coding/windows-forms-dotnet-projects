using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Home.CollectionHome;

public static class CollectionHomeScreenRegistration
{
    public static IServiceCollection AddCollectionHomeScreen(this IServiceCollection services)
    {
        #region Register this workflow starting screen

        services.AddTransient<CollectionHomeForm>();

        return services;

        #endregion
    }
}
