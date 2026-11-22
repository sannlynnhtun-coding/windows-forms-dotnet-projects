using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.DeletePosition;

#region Related declarations

public static class DeletePositionRegistration
{
    public static IServiceCollection AddDeletePositionFeature(this IServiceCollection services) => services.AddTransient<DeletePositionService>();
}

#endregion
