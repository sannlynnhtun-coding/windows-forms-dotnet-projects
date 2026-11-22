using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.TakeCafePayment;

#region Related declarations

public static class TakeCafePaymentRegistration
{
    public static IServiceCollection AddTakeCafePaymentFeature(this IServiceCollection services) => services
        .AddTransient<CafePointOfSaleSystem.PayForm>()
        .AddTransient<TakeCafePaymentService>();
}

#endregion
