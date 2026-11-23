using BusinessPracticeSystem.Features.Business.StationeryStock;
using BusinessPracticeSystem.Features.Business.BookstoreSales;
using BusinessPracticeSystem.Features.Business.HardwareBilling;
using BusinessPracticeSystem.Features.Catalog.PartyMaintenance;
using BusinessPracticeSystem.Features.Business.SupermarketCheckout;
using BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;
using BusinessPracticeSystem.Shared.Presentation;
using BusinessPracticeSystem.Features.Home.CollectionHome;
using Microsoft.Extensions.DependencyInjection;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using BusinessPracticeSystem.Features.Practice.PracticeSetup;

namespace BusinessPracticeSystem.Shared;

public static class AppServices
{
    public static ServiceProvider Build(PracticeContext? context = null)
    {
        #region Compose independently owned capabilities and explicit actions

        var services = new ServiceCollection();

        services.AddSingleton(context ?? PracticeDefaults.Context());

        services.AddSingleton<PracticeDatabase>();

        services.AddSingleton<PracticeSchema>();

        services.AddSingleton<PracticeFixtures>();

        services.AddSingleton<OperationLedger>();

        services.AddSingleton<StockCapability>();

        services.AddSingleton<SalePosting>();

        services.AddSingleton<CatalogCapability>();

        services.AddSingleton<PracticeNavigation>();

        services.AddStationeryStockScreen();

        services.AddShowStationeryStockFeature();

        services.AddSetStationeryReorderLevelFeature();

        services.AddReceiveStationeryStockFeature();

        services.AddIssueStationeryStockFeature();

        services.AddGetStationeryLowStockFeature();

        services.AddBookstoreSalesScreen();

        services.AddShowBookstoreSalesFeature();

        services.AddSaveBookstoreBookFeature();

        services.AddReceiveBookstoreStockFeature();

        services.AddCompleteBookstoreSaleFeature();

        services.AddGetBookstoreSalesFeature();

        services.AddHardwareBillingScreen();

        services.AddShowHardwareBillingFeature();

        services.AddCompleteHardwareSaleFeature();

        services.AddSupermarketCheckoutScreen();

        services.AddShowSupermarketCheckoutFeature();

        services.AddCompleteSupermarketSaleFeature();

        services.AddPartyMaintenanceScreen();

        services.AddGetPracticePartiesFeature();

        services.AddSavePracticePartyFeature();

        services.AddCatalogMaintenanceScreen();

        services.AddShowCatalogMaintenanceFeature();

        services.AddGetPracticeProductsFeature();

        services.AddSavePracticeProductFeature();

        services.AddSavePracticeBarcodeFeature();

        services.AddCollectionHomeScreen();

        services.AddShowCollectionHomeFeature();

        services.AddPracticeSetupScreen();

        services.AddShowPracticeSetupFeature();

        services.AddCreatePracticeWorkspaceFeature();

        services.AddResetPracticeWorkspaceFeature();

        return services.BuildServiceProvider();

        #endregion
    }
}
