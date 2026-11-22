using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateProductCompany;

#region Related declarations

public static class CreateProductCompanyRegistration
{
    public static IServiceCollection AddCreateProductCompanyFeature(this IServiceCollection services) => services.AddTransient<CreateProductCompanyService>();
}

#endregion
