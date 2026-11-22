using Microsoft.Extensions.DependencyInjection;


namespace BillingSystem.Features.CalculateBill;

#region Related declarations

public static class CalculateBillRegistration
{
    public static IServiceCollection AddCalculateBillFeature(this IServiceCollection services) => services.AddTransient<CalculateBillService>();
}

#endregion
