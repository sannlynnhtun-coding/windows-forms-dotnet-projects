using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateCompany;

#region Related declarations

public static class CreateCompanyRegistration
{
    public static IServiceCollection AddCreateCompanyFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.COMPANY>()
        .AddTransient<CreateCompanyService>();
}

#endregion
