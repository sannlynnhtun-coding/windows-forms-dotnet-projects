using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.UpdatePosition;

#region Related declarations

public static class UpdatePositionRegistration
{
    public static IServiceCollection AddUpdatePositionFeature(this IServiceCollection services) => services.AddTransient<UpdatePositionService>();
}

#endregion
