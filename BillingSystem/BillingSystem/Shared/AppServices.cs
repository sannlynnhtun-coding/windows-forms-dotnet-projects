using BillingSystem.Features.ShowBillingScreen;
using BillingSystem.Features.CalculateBill;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace BillingSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare services

        var services = new ServiceCollection();

        #endregion

        #region Add calculate bill feature

        services.AddCalculateBillFeature();

        services.AddShowBillingScreenFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
