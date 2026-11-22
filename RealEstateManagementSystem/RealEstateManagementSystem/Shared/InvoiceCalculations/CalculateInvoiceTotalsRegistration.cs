using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Shared.InvoiceCalculations;

#region Related declarations

public static class CalculateInvoiceTotalsRegistration
{
    public static IServiceCollection AddCalculateInvoiceTotalsFeature(this IServiceCollection services) => services.AddTransient<InvoiceCalculationsCalculateInvoiceTotalsService>();
}

#endregion
