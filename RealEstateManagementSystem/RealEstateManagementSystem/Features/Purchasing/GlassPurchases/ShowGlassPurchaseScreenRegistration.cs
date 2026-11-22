using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Purchasing.GlassPurchases;

#region Related declarations

public static class ShowGlassPurchaseScreenRegistration
{
    public static IServiceCollection AddShowGlassPurchaseScreenFeature(this IServiceCollection services) => services.AddTransient<RealEstateManagementSystem.GlassPurchase>();
}

#endregion
