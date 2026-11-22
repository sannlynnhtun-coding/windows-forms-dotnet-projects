using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Positions;

#region Related declarations

public static class DeletePositionRegistration
{
    public static IServiceCollection AddDeletePositionFeature(this IServiceCollection services) => services.AddTransient<PositionsDeletePositionService>();
}

#endregion
