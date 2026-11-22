using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

#region Related declarations

public static class EnrollStudentRegistration
{
    public static IServiceCollection AddEnrollStudentFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmEnrollStudents>()
        .AddTransient<StudentEnrollmentEnrollStudentService>();
}

#endregion
