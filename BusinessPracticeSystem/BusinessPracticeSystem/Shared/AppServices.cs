using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Shared;

public static class AppServices
{
    public static ServiceProvider Build()
    {
        #region Compose explicitly registered application dependencies

        var services = new ServiceCollection();

        return services.BuildServiceProvider();

        #endregion
    }
}
