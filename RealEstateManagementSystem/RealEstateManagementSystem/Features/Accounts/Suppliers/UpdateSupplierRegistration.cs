using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.Suppliers;

#region Related declarations

public static class UpdateSupplierRegistration
{
    public static IServiceCollection AddUpdateSupplierFeature(this IServiceCollection services) => services.AddTransient<SuppliersUpdateSupplierService>();
}

#endregion
