using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.CreateUnit;

#region Related declarations

public static class CreateUnitRegistration
{
    public static IServiceCollection AddCreateUnitFeature(this IServiceCollection services) => services.AddTransient<CreateUnitService>();
}

#endregion
