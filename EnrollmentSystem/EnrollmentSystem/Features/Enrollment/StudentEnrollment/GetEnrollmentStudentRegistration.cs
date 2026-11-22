using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

#region Related declarations

public static class GetEnrollmentStudentRegistration
{
    public static IServiceCollection AddGetEnrollmentStudentFeature(this IServiceCollection services) => services.AddTransient<StudentEnrollmentGetEnrollmentStudentService>();
}

#endregion
