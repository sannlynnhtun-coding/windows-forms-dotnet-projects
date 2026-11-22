using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

#region Related declarations

public static class GetEnrolledStudentsRegistration
{
    public static IServiceCollection AddGetEnrolledStudentsFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmEnrolledStudents>()
        .AddTransient<StudentEnrollmentGetEnrolledStudentsService>();
}

#endregion
