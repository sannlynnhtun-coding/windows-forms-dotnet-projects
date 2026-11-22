using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreatePurchaseInvoice;

#region Related declarations

public static class CreatePurchaseInvoiceRegistration
{
    public static IServiceCollection AddCreatePurchaseInvoiceFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.Purchase>()
        .AddTransient<CreatePurchaseInvoiceService>();
}

#endregion
