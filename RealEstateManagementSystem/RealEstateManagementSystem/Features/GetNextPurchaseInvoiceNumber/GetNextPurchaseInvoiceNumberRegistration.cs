using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetNextPurchaseInvoiceNumber;

#region Related declarations

public static class GetNextPurchaseInvoiceNumberRegistration
{
    public static IServiceCollection AddGetNextPurchaseInvoiceNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextPurchaseInvoiceNumberService>();
}

#endregion
