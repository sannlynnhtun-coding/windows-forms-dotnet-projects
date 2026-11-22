using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.UpdateUnit;

#region Related declarations

public static class UpdateUnitRegistration
{
    public static IServiceCollection AddUpdateUnitFeature(this IServiceCollection services) => services.AddTransient<UpdateUnitService>();
}

#endregion
