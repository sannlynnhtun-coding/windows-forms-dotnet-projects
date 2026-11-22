using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.EnrollStudent;

#region Related declarations

public static class EnrollStudentRegistration
{
    public static IServiceCollection AddEnrollStudentFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmEnrollStudents>()
        .AddTransient<EnrollStudentService>();
}

#endregion
