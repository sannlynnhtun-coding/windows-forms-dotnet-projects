using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Purchasing.PurchaseInvoices;

#region Related declarations

public static class GetNextPurchaseInvoiceNumberRegistration
{
    public static IServiceCollection AddGetNextPurchaseInvoiceNumberFeature(this IServiceCollection services) => services.AddTransient<PurchaseInvoicesGetNextPurchaseInvoiceNumberService>();
}

#endregion
