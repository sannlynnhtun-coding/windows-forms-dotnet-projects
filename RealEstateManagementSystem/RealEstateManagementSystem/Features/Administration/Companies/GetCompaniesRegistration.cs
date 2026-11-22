using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Administration.Companies;

#region Related declarations

public static class GetCompaniesRegistration
{
    public static IServiceCollection AddGetCompaniesFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.SELECTCOMPANY>()
        .AddTransient<CompaniesGetCompaniesService>();
}

#endregion
