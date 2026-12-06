namespace ElectronicsStock;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database and store infrastructure

        services.AddSingleton<ElectronicsStockDatabase>();

        services.AddSingleton<TechHubSession>();

        services.AddSingleton(TimeProvider.System);

        services.AddSingleton<StockCatalog>();

        services.AddSingleton<StoreSummary>();

        #endregion

        #region Login and home

        services.AddTransient<LoginForm>();

        services.AddTransient<LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<HomeShowOverviewService>();

        #endregion

        #region Cash checkout

        services.AddTransient<CheckoutForm>();

        services.AddTransient<CheckoutShowCheckoutService>();

        services.AddTransient<CheckoutShowAvailableDevicesService>();

        services.AddTransient<CheckoutCompleteSaleService>();

        #endregion

        #region Stock intake and serial lookup

        services.AddTransient<ReceiveStockForm>();

        services.AddTransient<IntakeShowIntakeService>();

        services.AddTransient<IntakeReceiveStockService>();

        services.AddTransient<SerialLookupForm>();

        services.AddTransient<SerialLookupFindUnitService>();

        #endregion

        #region Products and reports

        services.AddTransient<ProductsForm>();

        services.AddTransient<ProductsShowProductsService>();

        services.AddTransient<ProductsSaveProductService>();

        services.AddTransient<ReportsForm>();

        services.AddTransient<InventoryShowReportService>();

        #endregion

        #region Existing practice records and settings

        services.AddTransient<SettingsForm>();

        services.AddTransient<ElectronicsStockForm>();

        services.AddTransient<SerialEntryForm>();

        services.AddTransient<ElectronicsStockShowElectronicsStockService>();

        services.AddTransient<ElectronicsStockTask>();

        services.AddTransient<ElectronicsStockExecuteElectronicsStockService>();

        #endregion

        return services;
    }
}
