using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetSaleInvoiceReport;

#region Related declarations

public static class GetSaleInvoiceReportRegistration
{
    public static IServiceCollection AddGetSaleInvoiceReportFeature(this IServiceCollection services) => services.AddTransient<GetSaleInvoiceReportService>();
}

#endregion
