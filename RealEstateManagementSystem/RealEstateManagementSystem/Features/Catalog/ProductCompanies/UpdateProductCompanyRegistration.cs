using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.ProductCompanies;

#region Related declarations

public static class UpdateProductCompanyRegistration
{
    public static IServiceCollection AddUpdateProductCompanyFeature(this IServiceCollection services) => services.AddTransient<ProductCompaniesUpdateProductCompanyService>();
}

#endregion
