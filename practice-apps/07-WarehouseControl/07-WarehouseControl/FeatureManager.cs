namespace WarehouseControl;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Turso, operator and shared inventory services

        services.AddSingleton<WarehouseControlDatabase>();

        services.AddSingleton<WarehouseSession>();

        services.AddSingleton(TimeProvider.System);

        services.AddSingleton<InventoryCatalog>();

        services.AddSingleton<WarehouseLedger>();

        services.AddSingleton<MovementHistory>();

        #endregion

        #region Login and warehouse overview

        services.AddTransient<LoginForm>();

        services.AddTransient<LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<HomeShowOverviewService>();

        #endregion

        #region Warehouse movements

        services.AddTransient<ReceiveGoodsForm>();

        services.AddTransient<ReceivingReceiveGoodsService>();

        services.AddTransient<TransferStockForm>();

        services.AddTransient<TransferTransferStockService>();

        services.AddTransient<IssueStockForm>();

        services.AddTransient<DispatchIssueStockService>();

        services.AddTransient<CycleCountForm>();

        services.AddTransient<CycleCountPostCountService>();

        #endregion

        #region Inventory reporting and catalog maintenance

        services.AddTransient<StockReportForm>();

        services.AddTransient<BalancesShowBalancesService>();

        services.AddTransient<MovementHistoryForm>();

        services.AddTransient<HistoryShowHistoryService>();

        services.AddTransient<ProductsForm>();

        services.AddTransient<ProductsShowProductsService>();

        services.AddTransient<ProductsSaveProductService>();

        services.AddTransient<LocationsForm>();

        services.AddTransient<LocationsShowLocationsService>();

        services.AddTransient<LocationsSaveLocationService>();

        #endregion

        #region Existing practice tools

        services.AddTransient<SettingsForm>();

        services.AddTransient<WarehouseControlForm>();

        services.AddTransient<GoodsReceiptForm>();

        services.AddTransient<WarehouseControlShowWarehouseControlService>();

        services.AddTransient<WarehouseControlTask>();

        services.AddTransient<WarehouseControlExecuteWarehouseControlService>();

        #endregion

        return services;
    }
}
