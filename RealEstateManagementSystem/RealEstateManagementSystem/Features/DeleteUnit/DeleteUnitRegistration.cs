using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.DeleteUnit;

#region Related declarations

public static class DeleteUnitRegistration
{
    public static IServiceCollection AddDeleteUnitFeature(this IServiceCollection services) => services.AddTransient<DeleteUnitService>();
}

#endregion
