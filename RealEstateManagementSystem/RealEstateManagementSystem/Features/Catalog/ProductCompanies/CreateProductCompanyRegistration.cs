using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.ProductCompanies;

#region Related declarations

public static class CreateProductCompanyRegistration
{
    public static IServiceCollection AddCreateProductCompanyFeature(this IServiceCollection services) => services.AddTransient<ProductCompaniesCreateProductCompanyService>();
}

#endregion
