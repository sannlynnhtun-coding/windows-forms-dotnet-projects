using BakeryInventorySystem.Features.Home.Dashboard;
using BakeryInventorySystem.Shared.ReportPresentation;
using BakeryInventorySystem.Features.Reports.InventoryReports;
using BakeryInventorySystem.Features.Catalog.Products;
using BakeryInventorySystem.Shared.CatalogLookups;
using BakeryInventorySystem.Features.Administration.Users;
using BakeryInventorySystem.Shared.StockLookups;
using BakeryInventorySystem.Shared.StockCalculations;
using BakeryInventorySystem.Features.Stock.StockReceipts;
using BakeryInventorySystem.Features.Stock.StockIssues;
using BakeryInventorySystem.Features.Security.SignIn;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace BakeryInventorySystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare services

        var services = new ServiceCollection();

        #endregion

        #region Add singleton

        services.AddSingleton<BakeryInventorySystem.Shared.IDatabaseConnections, BakeryInventorySystem.Shared.DatabaseConnections>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddGetProductsFeature();

        services.AddGetProductDetailsFeature();

        services.AddGetProductCodesFeature();

        services.AddGetUsersFeature();

        services.AddGetUserDetailsFeature();

        services.AddGetNextProductNumberFeature();

        services.AddGetNextStockNumberFeature();

        services.AddCreateProductFeature();

        services.AddUpdateProductFeature();

        services.AddDeleteProductFeature();

        services.AddCreateUserFeature();

        services.AddUpdateUserFeature();

        services.AddDeleteUserFeature();

        services.AddCalculateStockTotalFeature();

        services.AddReceiveStockFeature();

        services.AddCancelStockReceiptFeature();

        services.AddGetStockReceiptsFeature();

        services.AddIssueStockFeature();

        services.AddCancelStockIssueFeature();

        services.AddGetStockIssuesFeature();

        services.AddGetStockReceiptReportFeature();

        services.AddGetStockIssueReportFeature();

        services.AddGetProductCatalogReportFeature();

        services.AddShowBakeryInventoryReportsFeature();

        services.AddShowBakeryReportPreviewFeature();

        services.AddShowBakeryDashboardFeature();

        services.AddAuthenticateUserFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
