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
        #region Prepare operation data

        var services = new ServiceCollection();

        #endregion

        #region Apply operation changes

        services.AddQuotePizzaOrderFeature();

        services.AddTakePizzaPaymentFeature();

        services.AddShowPizzaOrderScreenFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
