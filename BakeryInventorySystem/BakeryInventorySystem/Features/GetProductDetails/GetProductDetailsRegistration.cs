using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetProductDetails;

#region Related declarations

public static class GetProductDetailsRegistration
{
    public static IServiceCollection AddGetProductDetailsFeature(this IServiceCollection services) => services.AddTransient<GetProductDetailsService>();
}

#endregion
