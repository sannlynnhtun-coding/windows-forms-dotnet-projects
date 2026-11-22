using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.Suppliers;

#region Related declarations

public static class CreateSupplierRegistration
{
    public static IServiceCollection AddCreateSupplierFeature(this IServiceCollection services) => services.AddTransient<SuppliersCreateSupplierService>();
}

#endregion
