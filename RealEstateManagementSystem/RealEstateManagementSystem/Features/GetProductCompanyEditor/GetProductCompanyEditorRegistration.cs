using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetProductCompanyEditor;

#region Related declarations

public static class GetProductCompanyEditorRegistration
{
    public static IServiceCollection AddGetProductCompanyEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.PRODUCTCOMPANY>()
        .AddTransient<GetProductCompanyEditorService>();
}

#endregion
