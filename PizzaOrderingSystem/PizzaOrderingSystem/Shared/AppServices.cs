using PizzaOrderingSystem.Features.ShowPizzaOrderScreen;
using PizzaOrderingSystem.Features.QuotePizzaOrder;
using PizzaOrderingSystem.Features.TakePizzaPayment;
using System;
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

        services.AddQuotePizzaOrderFeature();

        services.AddTakePizzaPaymentFeature();

        services.AddShowPizzaOrderScreenFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
