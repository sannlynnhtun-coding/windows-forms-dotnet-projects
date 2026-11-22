using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetEstateLookups;

#region Related declarations

public static class GetEstateLookupsRegistration
{
    public static IServiceCollection AddGetEstateLookupsFeature(this IServiceCollection services) => services.AddTransient<GetEstateLookupsService>();
}

#endregion
