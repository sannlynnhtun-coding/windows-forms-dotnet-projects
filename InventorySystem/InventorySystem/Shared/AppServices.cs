using InventorySystem.Features.ShowInventoryDashboard;
using InventorySystem.Features.ShowInventoryReports;
using InventorySystem.Features.IssueStock;
using InventorySystem.Features.ReturnStock;
using InventorySystem.Features.GetItems;
using InventorySystem.Features.GetItemDetails;
using InventorySystem.Features.GetCategories;
using InventorySystem.Features.GetUnits;
using InventorySystem.Features.GetUsers;
using InventorySystem.Features.CreateUser;
using InventorySystem.Features.UpdateUser;
using InventorySystem.Features.DeleteUser;
using InventorySystem.Features.CreateUnit;
using InventorySystem.Features.UpdateUnit;
using InventorySystem.Features.DeleteUnit;
using InventorySystem.Features.CreateCategory;
using InventorySystem.Features.UpdateCategory;
using InventorySystem.Features.DeleteCategory;
using InventorySystem.Features.UpdateItem;
using InventorySystem.Features.DeleteItem;
using InventorySystem.Features.ReceiveStock;
using InventorySystem.Features.GetCustomers;
using InventorySystem.Features.GetCustomerDetails;
using InventorySystem.Features.GetAvailableStock;
using InventorySystem.Features.GetReturnTransactions;
using InventorySystem.Features.GetReturnCustomer;
using InventorySystem.Features.GetReturnableStock;
using InventorySystem.Features.GetStockOutHistory;
using InventorySystem.Features.GetReturnedStockHistory;
using InventorySystem.Features.GetItemCatalogReport;
using InventorySystem.Features.GetStockInReport;
using InventorySystem.Features.GetStockOutReport;
using InventorySystem.Features.GetReturnedStockReport;
using InventorySystem.Features.GetInventoryReport;
using InventorySystem.Features.AuthenticateUser;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace InventorySystem.Shared;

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

        services.AddSingleton<InventorySystem.Shared.IDatabaseConnections, InventorySystem.Shared.DatabaseConnections>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddGetItemsFeature();

        services.AddGetItemDetailsFeature();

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
