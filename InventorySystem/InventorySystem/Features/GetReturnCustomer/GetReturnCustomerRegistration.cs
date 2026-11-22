using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetReturnCustomer;

#region Related declarations

public static class GetReturnCustomerRegistration
{
    public static IServiceCollection AddGetReturnCustomerFeature(this IServiceCollection services) => services.AddTransient<GetReturnCustomerService>();
}

#endregion
