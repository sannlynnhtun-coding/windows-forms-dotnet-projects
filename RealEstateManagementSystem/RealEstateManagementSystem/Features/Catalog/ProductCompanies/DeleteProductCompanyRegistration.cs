using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.ProductCompanies;

#region Related declarations

public static class DeleteProductCompanyRegistration
{
    public static IServiceCollection AddDeleteProductCompanyFeature(this IServiceCollection services) => services.AddTransient<ProductCompaniesDeleteProductCompanyService>();
}

#endregion
