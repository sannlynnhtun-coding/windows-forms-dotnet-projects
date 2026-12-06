using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.Sales.Checkout;

#region Related declarations

public static class TakeCafePaymentRegistration
{
    public static IServiceCollection AddTakeCafePaymentFeature(this IServiceCollection services) => services
        .AddTransient<CafePointOfSaleSystem.PayForm>()
        .AddTransient<CheckoutTakeCafePaymentService>();
}

#endregion
