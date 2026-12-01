using BusinessPracticeSystem.Features.Business.BookstoreSales;
using BusinessPracticeSystem.Features.Business.HardwareBilling;
using BusinessPracticeSystem.Features.Business.StationeryStock;
using BusinessPracticeSystem.Features.Business.SupermarketCheckout;
using BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;
using BusinessPracticeSystem.Features.Catalog.PartyMaintenance;
using BusinessPracticeSystem.Features.Home.CollectionHome;
using BusinessPracticeSystem.Features.Practice.PracticeSetup;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Stationery stock workflow

        services.AddTransient<StationeryStockForm>();
        services.AddTransient<StationeryStockShowStationeryStockService>();
        services.AddTransient<StationeryStockSetStationeryReorderLevelService>();
        services.AddTransient<StationeryStockReceiveStationeryStockService>();
        services.AddTransient<StationeryStockIssueStationeryStockService>();
        services.AddTransient<StationeryStockGetStationeryLowStockService>();

        #endregion

        #region Bookstore sales workflow

        services.AddTransient<BookstoreSalesForm>();
        services.AddTransient<BookstoreSalesShowBookstoreSalesService>();
        services.AddTransient<BookstoreSalesSaveBookstoreBookService>();
        services.AddTransient<BookstoreSalesReceiveBookstoreStockService>();
        services.AddTransient<BookstoreSalesCompleteBookstoreSaleService>();
        services.AddTransient<BookstoreSalesGetBookstoreSalesService>();

        #endregion

        #region Hardware billing workflow

        services.AddTransient<HardwareBillingForm>();
        services.AddTransient<HardwareBillingShowHardwareBillingService>();
        services.AddTransient<HardwareBillingCompleteHardwareSaleService>();

        #endregion

        #region Supermarket checkout workflow

        services.AddTransient<SupermarketCheckoutForm>();
        services.AddTransient<SupermarketCheckoutShowSupermarketCheckoutService>();
        services.AddTransient<SupermarketCheckoutCompleteSupermarketSaleService>();

        #endregion

        #region Party maintenance workflow

        services.AddTransient<PartyMaintenanceForm>();
        services.AddTransient<PartyMaintenanceGetPracticePartiesService>();
        services.AddTransient<PartyMaintenanceSavePracticePartyService>();

        #endregion

        #region Catalog maintenance workflow

        services.AddTransient<CatalogMaintenanceForm>();
        services.AddTransient<CatalogMaintenanceShowCatalogMaintenanceService>();
        services.AddTransient<CatalogMaintenanceGetPracticeProductsService>();
        services.AddTransient<CatalogMaintenanceSavePracticeProductService>();
        services.AddTransient<CatalogMaintenanceSavePracticeBarcodeService>();

        #endregion

        #region Collection home workflow

        services.AddTransient<CollectionHomeForm>();
        services.AddTransient<CollectionHomeShowCollectionHomeService>();

        #endregion

        #region Practice setup workflow

        services.AddTransient<PracticeSetupForm>();
        services.AddTransient<PracticeSetupShowPracticeSetupService>();
        services.AddTransient<PracticeSetupCreatePracticeWorkspaceService>();
        services.AddTransient<PracticeSetupResetPracticeWorkspaceService>();

        #endregion

        return services;
    }
}
