using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetUnits;

#region Related declarations

public static class GetUnitsRegistration
{
    public static IServiceCollection AddGetUnitsFeature(this IServiceCollection services) => services.AddTransient<GetUnitsService>();
}

#endregion
