using CafeBilling.Features.Catalog.Products;
using CafeBilling.Features.Counter.Billing;
using CafeBilling.Features.Owner.DayClose;
using CafeBilling.Features.Reports.Sales;
using CafeBilling.Features.Business.CafeBilling;
using CafeBilling.Shared.Database;

namespace CafeBilling;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<CafeBillingDatabase>();

        #endregion

        #region CafeBilling workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<CafeBilling.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<CafeBilling.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<CafeBilling.Shared.Reporting.DailySalesReader>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<CafeSettingsService>();

        services.AddTransient<CafeBillingForm>();

        services.AddTransient<DayCloseForm>();

        services.AddTransient<CashPaymentForm>();

        services.AddTransient<ProductsForm>();

        #endregion

        #region Café billing, catalog and day close

        services.AddSingleton<CafeSession>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddTransient<BillingShowBillingService>();

        services.AddTransient<BillingCheckoutTask>();

        services.AddTransient<BillingCheckoutService>();

        services.AddTransient<ProductsShowProductsService>();

        services.AddTransient<ProductsSaveVariantTask>();

        services.AddTransient<ProductsSaveVariantService>();

        services.AddTransient<SalesShowDailySalesService>();

        services.AddTransient<DayCloseShowDayCloseService>();

        services.AddTransient<DayCloseCloseDayTask>();

        services.AddTransient<DayCloseCloseDayService>();

        #endregion

        return services;
    }
}
