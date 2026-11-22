using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.UpdateLeave;

#region Related declarations

public static class UpdateLeaveRegistration
{
    public static IServiceCollection AddUpdateLeaveFeature(this IServiceCollection services) => services.AddTransient<UpdateLeaveService>();
}

#endregion
