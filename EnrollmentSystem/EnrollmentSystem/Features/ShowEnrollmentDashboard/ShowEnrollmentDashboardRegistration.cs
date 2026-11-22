using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.ShowEnrollmentDashboard;

#region Related declarations

public static class ShowEnrollmentDashboardRegistration
{
    public static IServiceCollection AddShowEnrollmentDashboardFeature(this IServiceCollection services) => services.AddTransient<EnrollmentSystem.Form1>();
}

#endregion
