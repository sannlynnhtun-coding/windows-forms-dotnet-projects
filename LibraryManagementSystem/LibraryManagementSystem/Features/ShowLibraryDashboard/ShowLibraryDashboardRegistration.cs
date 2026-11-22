using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.ShowLibraryDashboard;

#region Related declarations

public static class ShowLibraryDashboardRegistration
{
    public static IServiceCollection AddShowLibraryDashboardFeature(this IServiceCollection services) => services.AddTransient<LibraryManagementSystem.Form1>();
}

#endregion
