using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Sales.SaleInvoices;

#region Related declarations

public static class GetNextSaleInvoiceNumberRegistration
{
    public static IServiceCollection AddGetNextSaleInvoiceNumberFeature(this IServiceCollection services) => services.AddTransient<SaleInvoicesGetNextSaleInvoiceNumberService>();
}

#endregion
