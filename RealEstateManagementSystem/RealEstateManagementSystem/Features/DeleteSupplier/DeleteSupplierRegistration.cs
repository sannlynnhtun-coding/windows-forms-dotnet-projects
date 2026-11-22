using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.DeleteSupplier;

#region Related declarations

public static class DeleteSupplierRegistration
{
    public static IServiceCollection AddDeleteSupplierFeature(this IServiceCollection services) => services.AddTransient<DeleteSupplierService>();
}

#endregion
