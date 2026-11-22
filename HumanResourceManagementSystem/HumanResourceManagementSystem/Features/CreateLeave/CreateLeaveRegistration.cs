using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.CreateLeave;

#region Related declarations

public static class CreateLeaveRegistration
{
    public static IServiceCollection AddCreateLeaveFeature(this IServiceCollection services) => services.AddTransient<CreateLeaveService>();
}

#endregion
