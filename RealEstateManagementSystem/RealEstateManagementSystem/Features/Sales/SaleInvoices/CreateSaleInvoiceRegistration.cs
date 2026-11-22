using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Sales.SaleInvoices;

#region Related declarations

public static class CreateSaleInvoiceRegistration
{
    public static IServiceCollection AddCreateSaleInvoiceFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.SALESINVOICEcs>()
        .AddTransient<SaleInvoicesCreateSaleInvoiceService>();
}

#endregion
