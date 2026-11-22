using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.Suppliers;

#region Related declarations

public static class DeleteSupplierRegistration
{
    public static IServiceCollection AddDeleteSupplierFeature(this IServiceCollection services) => services.AddTransient<SuppliersDeleteSupplierService>();
}

#endregion
