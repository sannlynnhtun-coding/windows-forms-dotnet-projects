using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Students.StudentRecords;

#region Related declarations

public static class CreateStudentRegistration
{
    public static IServiceCollection AddCreateStudentFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmAddStudent>()
        .AddTransient<StudentRecordsCreateStudentService>();
}

#endregion
