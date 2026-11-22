using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Students.StudentRecords;

#region Related declarations

public static class CalculateStudentAgeRegistration
{
    public static IServiceCollection AddCalculateStudentAgeFeature(this IServiceCollection services) => services.AddTransient<StudentRecordsCalculateStudentAgeService>();
}

#endregion
