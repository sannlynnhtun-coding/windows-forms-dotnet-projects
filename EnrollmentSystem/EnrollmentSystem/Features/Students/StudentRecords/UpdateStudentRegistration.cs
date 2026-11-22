using System;
using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Students.StudentRecords;

#region Related declarations

public static class UpdateStudentRegistration
{
    public static IServiceCollection AddUpdateStudentFeature(this IServiceCollection services) => services
        .AddTransient<Func<string, EnrollmentSystem.frmEditStudent>>(sp => id => new(id, sp))
        .AddTransient<StudentRecordsUpdateStudentService>();
}

#endregion
