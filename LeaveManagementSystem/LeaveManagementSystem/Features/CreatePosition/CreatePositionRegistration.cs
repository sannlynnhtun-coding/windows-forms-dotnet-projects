using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.CreatePosition;

#region Related declarations

public static class CreatePositionRegistration
{
    public static IServiceCollection AddCreatePositionFeature(this IServiceCollection services) => services.AddTransient<CreatePositionService>();
}

#endregion
