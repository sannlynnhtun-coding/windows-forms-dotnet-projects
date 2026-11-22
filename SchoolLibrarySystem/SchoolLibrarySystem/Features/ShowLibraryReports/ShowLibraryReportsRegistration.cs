using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.ShowLibraryReports;

#region Related declarations

public static class ShowLibraryReportsRegistration
{
    public static IServiceCollection AddShowLibraryReportsFeature(this IServiceCollection services) => services.AddTransient<SchoolLibrarySystem.frmReport>();
}

#endregion
