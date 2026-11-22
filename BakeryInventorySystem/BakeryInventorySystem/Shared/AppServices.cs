using BakeryInventorySystem.Features.ShowBakeryDashboard;
using BakeryInventorySystem.Features.ShowBakeryReportPreview;
using BakeryInventorySystem.Features.ShowBakeryInventoryReports;
using BakeryInventorySystem.Features.GetStockReceiptReport;
using BakeryInventorySystem.Features.GetStockIssueReport;
using BakeryInventorySystem.Features.GetProductCatalogReport;
using BakeryInventorySystem.Features.GetProducts;
using BakeryInventorySystem.Features.GetProductDetails;
using BakeryInventorySystem.Features.GetProductCodes;
using BakeryInventorySystem.Features.GetUsers;
using BakeryInventorySystem.Features.GetUserDetails;
using BakeryInventorySystem.Features.GetNextProductNumber;
using BakeryInventorySystem.Features.GetNextStockNumber;
using BakeryInventorySystem.Features.CreateProduct;
using BakeryInventorySystem.Features.UpdateProduct;
using BakeryInventorySystem.Features.DeleteProduct;
using BakeryInventorySystem.Features.CreateUser;
using BakeryInventorySystem.Features.UpdateUser;
using BakeryInventorySystem.Features.DeleteUser;
using BakeryInventorySystem.Features.CalculateStockTotal;
using BakeryInventorySystem.Features.ReceiveStock;
using BakeryInventorySystem.Features.CancelStockReceipt;
using BakeryInventorySystem.Features.GetStockReceipts;
using BakeryInventorySystem.Features.IssueStock;
using BakeryInventorySystem.Features.CancelStockIssue;
using BakeryInventorySystem.Features.GetStockIssues;
using BakeryInventorySystem.Features.AuthenticateUser;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace BakeryInventorySystem.Shared;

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
