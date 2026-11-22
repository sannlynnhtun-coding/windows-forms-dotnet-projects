using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetProductCodes;

#region Related declarations

public static class GetProductCodesRegistration
{
    public static IServiceCollection AddGetProductCodesFeature(this IServiceCollection services) => services.AddTransient<GetProductCodesService>();
}

#endregion
