using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

#region Related declarations

public static class GetLevelSubjectsRegistration
{
    public static IServiceCollection AddGetLevelSubjectsFeature(this IServiceCollection services) => services.AddTransient<StudentEnrollmentGetLevelSubjectsService>();
}

#endregion
