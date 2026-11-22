using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetStudents;

#region Related declarations

public static class GetStudentsRegistration
{
    public static IServiceCollection AddGetStudentsFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmListofStudents>()
        .AddTransient<GetStudentsService>();
}

#endregion
