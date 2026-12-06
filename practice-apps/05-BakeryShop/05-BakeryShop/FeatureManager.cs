using BakeryShop.Features.Business.BakeryShop;
using BakeryShop.Features.Catalog.Products;
using BakeryShop.Features.Counter.Billing;
using BakeryShop.Features.Home.Overview;
using BakeryShop.Features.Inventory.Stock;
using BakeryShop.Features.Login.SignIn;
using BakeryShop.Features.Owner.DayClose;
using BakeryShop.Features.Production.Batch;
using BakeryShop.Features.Reports.Daily;

namespace BakeryShop;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Practice session and local Turso storage

        services.AddSingleton<BakeryShopDatabase>();

        services.AddSingleton<BakerySession>();

        services.AddSingleton(TimeProvider.System);

        services.AddSingleton<BakeryStockLedger>();

        services.AddSingleton<BakeryDailyActivityReader>();

        #endregion

        #region Login and Home workflows

        services.AddTransient<LoginForm>();

        services.AddTransient<LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<HomeShowOverviewService>();

        #endregion

        #region Counter and cash payment

        services.AddTransient<BakeryShopForm>();

        services.AddTransient<CashPaymentForm>();

        services.AddTransient<BillingShowCounterService>();

        services.AddTransient<BillingCheckoutService>();

        services.AddTransient<BillingCheckoutTask>();

        #endregion

        #region Production and inventory

        services.AddTransient<ProductionEntryForm>();

        services.AddTransient<ProductionShowProductionService>();

        services.AddTransient<ProductionRecordProductionService>();

        services.AddTransient<StockForm>();

        services.AddTransient<StockShowStockService>();

        services.AddTransient<StockRecordWasteService>();

        services.AddTransient<StockRecordIngredientService>();

        #endregion

        #region Owner catalog and drawer

        services.AddTransient<ProductsForm>();

        services.AddTransient<ProductsShowProductsService>();

        services.AddTransient<ProductsSaveProductService>();

        services.AddTransient<DayCloseForm>();

        services.AddTransient<DayCloseShowDayCloseService>();

        services.AddTransient<DayCloseCloseDayService>();

        services.AddTransient<DayCloseTask>();

        #endregion

        #region Reports and settings

        services.AddTransient<ReportsForm>();

        services.AddTransient<DailyShowDailyReportService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<BakeryShowSettingsService>();

        services.AddTransient<BakerySaveSettingsService>();

        #endregion

        return services;
    }
}
