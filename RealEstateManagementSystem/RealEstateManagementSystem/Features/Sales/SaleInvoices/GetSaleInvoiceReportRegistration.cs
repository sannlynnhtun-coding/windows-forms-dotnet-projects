using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Sales.SaleInvoices;

#region Related declarations

public static class GetSaleInvoiceReportRegistration
{
    public static IServiceCollection AddGetSaleInvoiceReportFeature(this IServiceCollection services) => services.AddTransient<SaleInvoicesGetSaleInvoiceReportService>();
}

#endregion
