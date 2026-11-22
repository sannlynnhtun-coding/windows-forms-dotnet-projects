using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Positions;

#region Related declarations

public static class CreatePositionRegistration
{
    public static IServiceCollection AddCreatePositionFeature(this IServiceCollection services) => services.AddTransient<PositionsCreatePositionService>();
}

#endregion
