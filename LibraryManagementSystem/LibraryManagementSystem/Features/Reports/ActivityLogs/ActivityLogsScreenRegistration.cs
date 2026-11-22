using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Features.Reports.ActivityLogs;

#region Related declarations

public static class ActivityLogsScreenRegistration
{
    public static IServiceCollection AddActivityLogsScreen(this IServiceCollection services) => services.AddTransient<LibraryManagementSystem.frmLogs>();
}

#endregion
