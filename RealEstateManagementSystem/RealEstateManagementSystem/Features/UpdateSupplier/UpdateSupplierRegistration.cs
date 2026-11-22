using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.UpdateSupplier;

#region Related declarations

public static class UpdateSupplierRegistration
{
    public static IServiceCollection AddUpdateSupplierFeature(this IServiceCollection services) => services.AddTransient<UpdateSupplierService>();
}

#endregion
