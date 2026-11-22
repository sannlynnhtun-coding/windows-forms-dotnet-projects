using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdateProductCompany;

#region Related declarations

public static class UpdateProductCompanyRegistration
{
    public static IServiceCollection AddUpdateProductCompanyFeature(this IServiceCollection services) => services.AddTransient<UpdateProductCompanyService>();
}

#endregion
