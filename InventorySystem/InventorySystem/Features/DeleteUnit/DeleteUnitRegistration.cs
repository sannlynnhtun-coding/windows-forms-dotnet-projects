using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.DeleteUnit;

#region Related declarations

public static class DeleteUnitRegistration
{
    public static IServiceCollection AddDeleteUnitFeature(this IServiceCollection services) => services.AddTransient<DeleteUnitService>();
}

#endregion
