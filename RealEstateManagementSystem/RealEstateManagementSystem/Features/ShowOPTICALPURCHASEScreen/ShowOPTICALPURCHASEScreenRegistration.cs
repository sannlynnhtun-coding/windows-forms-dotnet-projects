using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.ShowOPTICALPURCHASEScreen;

#region Related declarations

public static class ShowOPTICALPURCHASEScreenRegistration
{
    public static IServiceCollection AddShowOPTICALPURCHASEScreenFeature(this IServiceCollection services) => services.AddTransient<RealEstateManagementSystem.OPTICALPURCHASE>();
}

#endregion
