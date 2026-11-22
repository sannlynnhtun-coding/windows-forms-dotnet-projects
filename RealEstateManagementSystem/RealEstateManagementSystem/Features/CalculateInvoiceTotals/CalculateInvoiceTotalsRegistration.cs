using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CalculateInvoiceTotals;

#region Related declarations

public static class CalculateInvoiceTotalsRegistration
{
    public static IServiceCollection AddCalculateInvoiceTotalsFeature(this IServiceCollection services) => services.AddTransient<CalculateInvoiceTotalsService>();
}

#endregion
