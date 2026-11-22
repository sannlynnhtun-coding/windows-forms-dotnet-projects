using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdateCompany;

#region Related declarations

public static class UpdateCompanyRegistration
{
    public static IServiceCollection AddUpdateCompanyFeature(this IServiceCollection services) => services.AddTransient<UpdateCompanyService>();
}

#endregion
