using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.DeleteProductCompany;

#region Related declarations

public static class DeleteProductCompanyRegistration
{
    public static IServiceCollection AddDeleteProductCompanyFeature(this IServiceCollection services) => services.AddTransient<DeleteProductCompanyService>();
}

#endregion
