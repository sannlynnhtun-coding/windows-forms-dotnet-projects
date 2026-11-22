using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetEnrollmentStudent;

#region Related declarations

public static class GetEnrollmentStudentRegistration
{
    public static IServiceCollection AddGetEnrollmentStudentFeature(this IServiceCollection services) => services.AddTransient<GetEnrollmentStudentService>();
}

#endregion
