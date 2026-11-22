using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.ShowGlassPurchaseScreen;

#region Related declarations

public static class ShowGlassPurchaseScreenRegistration
{
    public static IServiceCollection AddShowGlassPurchaseScreenFeature(this IServiceCollection services) => services.AddTransient<RealEstateManagementSystem.GlassPurchase>();
}

#endregion
