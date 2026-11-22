using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Purchasing.OpticalPurchases;

#region Related declarations

public static class ShowOPTICALPURCHASEScreenRegistration
{
    public static IServiceCollection AddShowOPTICALPURCHASEScreenFeature(this IServiceCollection services) => services.AddTransient<RealEstateManagementSystem.OPTICALPURCHASE>();
}

#endregion
