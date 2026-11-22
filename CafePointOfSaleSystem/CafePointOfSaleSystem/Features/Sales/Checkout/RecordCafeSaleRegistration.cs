using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.Sales.Checkout;

#region Related declarations

public static class RecordCafeSaleRegistration
{
    public static IServiceCollection AddRecordCafeSaleFeature(this IServiceCollection services) => services.AddTransient<CheckoutRecordCafeSaleService>();
}

#endregion
