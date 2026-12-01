using PizzaOrderingSystem.Features.Ordering.PizzaOrders;
using System;
using System.IO;
using global::Shared;
using Microsoft.Extensions.DependencyInjection;

namespace PizzaOrderingSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare services

        var services = new ServiceCollection();

        #endregion

        #region Add quote pizza order feature

        var remoteUrl = Environment.GetEnvironmentVariable("PIZZA_ORDERING_TURSO_URL")?.Trim();
        var filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PizzaOrderingSystem",
            "pizza.db");

        services.AddSingleton(
            new PizzaMenuCatalog(
            filePath,
            remoteUrl.IsNullOrEmpty() ? null : remoteUrl,
            Environment.GetEnvironmentVariable("PIZZA_ORDERING_TURSO_AUTH_TOKEN")));

        services.AddQuotePizzaOrderFeature();

        services.AddTakePizzaPaymentFeature();

        services.AddShowPizzaOrderScreenFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
