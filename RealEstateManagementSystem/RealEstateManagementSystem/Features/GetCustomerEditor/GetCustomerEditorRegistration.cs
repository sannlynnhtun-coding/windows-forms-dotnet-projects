using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetCustomerEditor;

#region Related declarations

public static class GetCustomerEditorRegistration
{
    public static IServiceCollection AddGetCustomerEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.CUSTOMER>()
        .AddTransient<GetCustomerEditorService>();
}

#endregion
