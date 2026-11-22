using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Stock.StockReturns;

#region Related declarations

public static class GetReturnCustomerRegistration
{
    public static IServiceCollection AddGetReturnCustomerFeature(this IServiceCollection services) => services.AddTransient<StockReturnsGetReturnCustomerService>();
}

#endregion
