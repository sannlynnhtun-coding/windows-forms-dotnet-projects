using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.ShowLibraryDashboard;

#region Related declarations

public static class ShowLibraryDashboardRegistration
{
    public static IServiceCollection AddShowLibraryDashboardFeature(this IServiceCollection services) => services.AddTransient<SchoolLibrarySystem.Form1>();
}

#endregion
