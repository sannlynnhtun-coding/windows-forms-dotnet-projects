using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Administration.Companies;

#region Related declarations

public static class UpdateCompanyRegistration
{
    public static IServiceCollection AddUpdateCompanyFeature(this IServiceCollection services) => services.AddTransient<CompaniesUpdateCompanyService>();
}

#endregion
