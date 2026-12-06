using BookstoreSales.Features.Business.BookstoreSales;
using BookstoreSales.Shared.Database;

namespace BookstoreSales;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<BookstoreSalesDatabase>();

        #endregion

        #region BookstoreSales workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<BookstoreSales.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<BookstoreSales.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<BookstoreSalesForm>();

        services.AddTransient<BookCatalogForm>();

        services.AddTransient<BookstoreSalesShowBookstoreSalesService>();

        services.AddTransient<BookstoreSalesTask>();

        services.AddTransient<BookstoreSalesExecuteBookstoreSalesService>();

        #endregion

        return services;
    }
}
