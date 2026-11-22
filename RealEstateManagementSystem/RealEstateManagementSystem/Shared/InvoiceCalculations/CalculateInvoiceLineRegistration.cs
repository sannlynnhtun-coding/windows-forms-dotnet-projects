using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Shared.InvoiceCalculations;

#region Related declarations

public static class CalculateInvoiceLineRegistration
{
    public static IServiceCollection AddCalculateInvoiceLineFeature(this IServiceCollection services) => services.AddTransient<InvoiceCalculationsCalculateInvoiceLineService>();
}

#endregion
