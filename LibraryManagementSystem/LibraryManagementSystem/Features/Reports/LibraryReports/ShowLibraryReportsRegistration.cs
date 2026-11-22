using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Reports.LibraryReports;

#region Related declarations

public static class ShowLibraryReportsRegistration
{
    public static IServiceCollection AddShowLibraryReportsFeature(this IServiceCollection services) => services.AddTransient<LibraryManagementSystem.frmReport>();
}

#endregion
