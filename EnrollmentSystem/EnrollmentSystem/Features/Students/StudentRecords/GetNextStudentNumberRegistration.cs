using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Students.StudentRecords;

#region Related declarations

public static class GetNextStudentNumberRegistration
{
    public static IServiceCollection AddGetNextStudentNumberFeature(this IServiceCollection services) => services.AddTransient<StudentRecordsGetNextStudentNumberService>();
}

#endregion
