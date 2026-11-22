using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.DeleteLeave;

#region Related declarations

public static class DeleteLeaveRegistration
{
    public static IServiceCollection AddDeleteLeaveFeature(this IServiceCollection services) => services.AddTransient<DeleteLeaveService>();
}

#endregion
