using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetPositions;

#region Related declarations

public static class GetPositionsRegistration
{
    public static IServiceCollection AddGetPositionsFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmMaintenance>()
        .AddTransient<GetPositionsService>();
}

#endregion
