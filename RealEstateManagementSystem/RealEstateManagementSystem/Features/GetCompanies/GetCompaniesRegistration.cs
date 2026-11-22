using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetCompanies;

#region Related declarations

public static class GetCompaniesRegistration
{
    public static IServiceCollection AddGetCompaniesFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.SELECTCOMPANY>()
        .AddTransient<GetCompaniesService>();
}

#endregion
