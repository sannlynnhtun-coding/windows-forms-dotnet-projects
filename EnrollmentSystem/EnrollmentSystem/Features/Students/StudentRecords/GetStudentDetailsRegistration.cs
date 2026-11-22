using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Students.StudentRecords;

#region Related declarations

public static class GetStudentDetailsRegistration
{
    public static IServiceCollection AddGetStudentDetailsFeature(this IServiceCollection services) => services.AddTransient<StudentRecordsGetStudentDetailsService>();
}

#endregion
