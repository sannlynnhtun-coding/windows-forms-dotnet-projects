using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateSupplier;

#region Related declarations

public static class CreateSupplierRegistration
{
    public static IServiceCollection AddCreateSupplierFeature(this IServiceCollection services) => services.AddTransient<CreateSupplierService>();
}

#endregion
