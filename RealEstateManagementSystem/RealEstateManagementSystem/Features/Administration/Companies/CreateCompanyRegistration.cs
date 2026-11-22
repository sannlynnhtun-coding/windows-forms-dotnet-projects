using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Administration.Companies;

#region Related declarations

public static class CreateCompanyRegistration
{
    public static IServiceCollection AddCreateCompanyFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.COMPANY>()
        .AddTransient<CompaniesCreateCompanyService>();
}

#endregion
