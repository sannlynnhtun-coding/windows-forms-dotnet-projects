using BillingSystem.Features.Sales.Billing;
using System;
using System.IO;
using global::Shared;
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

        var remoteUrl = Environment.GetEnvironmentVariable("BILLING_TURSO_URL")?.Trim();
        var filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BillingSystem",
            "billing.db");

        services.AddSingleton(
            new BillingPriceCatalog(
            filePath,
            remoteUrl.IsNullOrZeroLength() ? null : remoteUrl,
            Environment.GetEnvironmentVariable("BILLING_TURSO_AUTH_TOKEN")));

        services.AddCalculateBillFeature();

        services.AddShowBillingScreenFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
