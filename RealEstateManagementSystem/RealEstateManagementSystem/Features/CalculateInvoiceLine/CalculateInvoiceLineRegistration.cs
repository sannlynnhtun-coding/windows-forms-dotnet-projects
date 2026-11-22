using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CalculateInvoiceLine;

#region Related declarations

public static class CalculateInvoiceLineRegistration
{
    public static IServiceCollection AddCalculateInvoiceLineFeature(this IServiceCollection services) => services.AddTransient<CalculateInvoiceLineService>();
}

#endregion
