using InventorySystem.Features.Administration.Settings;
using InventorySystem.Features.Home.Dashboard;
using InventorySystem.Features.Reports.InventoryReports;
using InventorySystem.Features.Stock.StockIssues;
using InventorySystem.Features.Stock.StockReturns;
using InventorySystem.Features.Catalog.Items;
using InventorySystem.Shared.CatalogLookups;
using InventorySystem.Features.Catalog.Units;
using InventorySystem.Features.Administration.Users;
using InventorySystem.Features.Catalog.Categories;
using InventorySystem.Features.Stock.StockIssueHistory;
using InventorySystem.Features.Stock.StockReturnHistory;
using InventorySystem.Features.Security.SignIn;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace InventorySystem.Shared;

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

        services.AddSingleton<InventorySystem.Shared.IDatabaseConnections, InventorySystem.Shared.DatabaseConnections>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddGetItemsFeature();

        services.AddGetItemDetailsFeature();

        services.AddSettingsScreen();

        services.AddGetCategoriesFeature();

        services.AddGetUnitsFeature();

        services.AddGetUsersFeature();

        services.AddCreateUserFeature();

        services.AddUpdateUserFeature();

        services.AddDeleteUserFeature();

        services.AddCreateUnitFeature();

        services.AddUpdateUnitFeature();

        services.AddDeleteUnitFeature();

        services.AddCreateCategoryFeature();

        services.AddUpdateCategoryFeature();

        services.AddDeleteCategoryFeature();

        services.AddUpdateItemFeature();

        services.AddDeleteItemFeature();

        services.AddReceiveStockFeature();

        services.AddGetCustomersFeature();

        services.AddGetCustomerDetailsFeature();

        services.AddGetAvailableStockFeature();

        services.AddGetReturnTransactionsFeature();

        services.AddGetReturnCustomerFeature();

        services.AddGetReturnableStockFeature();

        services.AddGetStockOutHistoryFeature();

        services.AddGetReturnedStockHistoryFeature();

        services.AddGetItemCatalogReportFeature();

        services.AddGetStockInReportFeature();

        services.AddGetStockOutReportFeature();

        services.AddGetReturnedStockReportFeature();

        services.AddGetInventoryReportFeature();

        services.AddIssueStockFeature();

        services.AddReturnStockFeature();

        services.AddShowInventoryReportsFeature();

        services.AddShowInventoryDashboardFeature();

        services.AddAuthenticateUserFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
