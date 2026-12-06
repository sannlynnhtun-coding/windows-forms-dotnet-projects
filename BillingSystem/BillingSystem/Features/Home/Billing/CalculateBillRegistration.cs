using Microsoft.Extensions.DependencyInjection;


namespace BillingSystem.Features.Sales.Billing;

#region Related declarations

public static class CalculateBillRegistration
{
    public static IServiceCollection AddCalculateBillFeature(this IServiceCollection services) => services.AddTransient<BillingCalculateBillService>();
}

#endregion
