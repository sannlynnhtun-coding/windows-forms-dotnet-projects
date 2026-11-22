using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.Suppliers;

#region Related declarations

public static class GetSupplierEditorRegistration
{
    public static IServiceCollection AddGetSupplierEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.SUPPLIER>()
        .AddTransient<SuppliersGetSupplierEditorService>();
}

#endregion
