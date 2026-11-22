using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetNextSaleInvoiceNumber;

#region Related declarations

public static class GetNextSaleInvoiceNumberRegistration
{
    public static IServiceCollection AddGetNextSaleInvoiceNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextSaleInvoiceNumberService>();
}

#endregion
