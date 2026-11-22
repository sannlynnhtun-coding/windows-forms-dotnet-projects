using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetTaxEditor;

#region Related declarations

public static class GetTaxEditorRegistration
{
    public static IServiceCollection AddGetTaxEditorFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.TAX>()
        .AddTransient<GetTaxEditorService>();
}

#endregion
