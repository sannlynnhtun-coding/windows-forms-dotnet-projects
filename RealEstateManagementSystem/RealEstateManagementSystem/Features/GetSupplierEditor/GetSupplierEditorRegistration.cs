using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetSupplierEditor;

#region Related declarations

public static class GetSupplierEditorRegistration
{
    public static IServiceCollection AddGetSupplierEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.SUPPLIER>()
        .AddTransient<GetSupplierEditorService>();
}

#endregion
