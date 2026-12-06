using RestaurantPos.Features.Business.RestaurantPos;
using RestaurantPos.Shared.Database;

namespace RestaurantPos;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<RestaurantPosDatabase>();

        services.AddSingleton<PosSession>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        #endregion

        #region RestaurantPos workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<RestaurantPos.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<RestaurantPos.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<RestaurantPos.Shared.Reporting.DailySalesReader>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<RestaurantPosForm>();

        services.AddTransient<MenuManagementForm>();

        services.AddTransient<KitchenDisplayForm>();

        #endregion

        #region Restaurant order kitchen and menu actions

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersOpenOrderTask>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersOpenOrderService>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersAddItemTask>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersAddItemService>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersSendOrderTask>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersSendOrderService>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersCancelOrderTask>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersCancelOrderService>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersVoidItemTask>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersVoidItemService>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersPayOrderTask>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersPayOrderService>();

        services.AddTransient<RestaurantPos.Features.Service.Kitchen.KitchenAdvanceKitchenTask>();

        services.AddTransient<RestaurantPos.Features.Service.Kitchen.KitchenAdvanceKitchenService>();

        services.AddTransient<RestaurantPos.Features.Catalog.Menu.MenuSaveMenuTask>();

        services.AddTransient<RestaurantPos.Features.Catalog.Menu.MenuSaveMenuService>();

        #endregion

        #region Read actions and additional screens

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersShowOrdersService>();

        services.AddTransient<RestaurantPos.Features.Service.Orders.OrdersGetOrderService>();

        services.AddTransient<RestaurantPos.Features.Service.Kitchen.KitchenShowKitchenService>();

        services.AddTransient<RestaurantPos.Features.Reports.Sales.SalesShowDailySalesService>();

        services.AddTransient<TableLayoutForm>();

        services.AddTransient<BillingForm>();

        services.AddTransient<ReportsForm>();

        services.AddTransient<RestaurantPos.Features.Catalog.Menu.MenuShowMenuService>();

        services.AddTransient<VoidReasonForm>();

        #endregion

        return services;
    }
}
