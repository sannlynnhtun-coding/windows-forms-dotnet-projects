using Microsoft.Extensions.DependencyInjection;

namespace EnrollmentSystem.Features.Students.StudentRecords;

#region Related declarations

public static class StudentRecordsScreenRegistration
{
    public static IServiceCollection AddStudentRecordsScreen(this IServiceCollection services) => services.AddTransient<EnrollmentSystem.frmListofStudents>();
}

#endregion
