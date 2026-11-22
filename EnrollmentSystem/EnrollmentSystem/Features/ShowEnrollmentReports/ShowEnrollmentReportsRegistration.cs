using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.ShowEnrollmentReports;

#region Related declarations

public static class ShowEnrollmentReportsRegistration
{
    public static IServiceCollection AddShowEnrollmentReportsFeature(this IServiceCollection services) => services.AddTransient<EnrollmentSystem.frmReports>();
}

#endregion
