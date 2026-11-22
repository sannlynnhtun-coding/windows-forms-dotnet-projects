using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetNextProductNumber;

#region Related declarations

public static class GetNextProductNumberRegistration
{
    public static IServiceCollection AddGetNextProductNumberFeature(this IServiceCollection services) => services.AddTransient<GetNextProductNumberService>();
}

#endregion
