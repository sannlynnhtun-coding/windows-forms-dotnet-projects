using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Purchasing.PurchaseInvoices;

#region Related declarations

public static class CreatePurchaseInvoiceRegistration
{
    public static IServiceCollection AddCreatePurchaseInvoiceFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.Purchase>()
        .AddTransient<PurchaseInvoicesCreatePurchaseInvoiceService>();
}

#endregion
