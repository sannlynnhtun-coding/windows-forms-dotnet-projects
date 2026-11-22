using Microsoft.Extensions.DependencyInjection;


namespace BillingSystem.Features.Sales.Billing;

#region Related declarations

public static class ShowBillingScreenRegistration
{
    public static IServiceCollection AddShowBillingScreenFeature(this IServiceCollection services) => services.AddTransient<BillingSystem.Form1>();
}

#endregion
