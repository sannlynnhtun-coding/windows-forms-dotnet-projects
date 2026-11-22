using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Students.StudentRecords;

#region Related declarations

public static class DeleteStudentRegistration
{
    public static IServiceCollection AddDeleteStudentFeature(this IServiceCollection services) => services.AddTransient<StudentRecordsDeleteStudentService>();
}

#endregion
