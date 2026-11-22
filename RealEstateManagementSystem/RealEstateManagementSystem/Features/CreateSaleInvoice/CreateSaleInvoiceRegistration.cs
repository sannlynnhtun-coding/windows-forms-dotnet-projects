using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateSaleInvoice;

#region Related declarations

public static class CreateSaleInvoiceRegistration
{
    public static IServiceCollection AddCreateSaleInvoiceFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.SALESINVOICEcs>()
        .AddTransient<CreateSaleInvoiceService>();
}

#endregion
