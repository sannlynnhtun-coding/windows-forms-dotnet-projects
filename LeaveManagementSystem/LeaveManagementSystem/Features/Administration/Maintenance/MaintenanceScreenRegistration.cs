using Microsoft.Extensions.DependencyInjection;

namespace LeaveManagementSystem.Features.Administration.Maintenance;

#region Related declarations

public static class MaintenanceScreenRegistration
{
    public static IServiceCollection AddMaintenanceScreen(this IServiceCollection services) => services.AddTransient<LeaveManagementSystem.frmMaintenance>();
}

#endregion
