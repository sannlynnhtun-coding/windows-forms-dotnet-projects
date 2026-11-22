using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Catalog.ProductCompanies;

#region Related declarations

public static class GetProductCompanyEditorRegistration
{
    public static IServiceCollection AddGetProductCompanyEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.PRODUCTCOMPANY>()
        .AddTransient<ProductCompaniesGetProductCompanyEditorService>();
}

#endregion
