using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetInvoiceItem;

#region Related declarations

public static class GetInvoiceItemRegistration
{
    public static IServiceCollection AddGetInvoiceItemFeature(this IServiceCollection services) => services.AddTransient<GetInvoiceItemService>();
}

#endregion
