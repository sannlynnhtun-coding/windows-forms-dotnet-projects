using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Positions;

#region Related declarations

public static class UpdatePositionRegistration
{
    public static IServiceCollection AddUpdatePositionFeature(this IServiceCollection services) => services.AddTransient<PositionsUpdatePositionService>();
}

#endregion
