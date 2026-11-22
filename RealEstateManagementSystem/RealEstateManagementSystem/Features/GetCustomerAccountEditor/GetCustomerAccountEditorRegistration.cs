using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetCustomerAccountEditor;

#region Related declarations

public static class GetCustomerAccountEditorRegistration
{
    public static IServiceCollection AddGetCustomerAccountEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.CUSTOMERENTRY>()
        .AddTransient<GetCustomerAccountEditorService>();
}

#endregion
