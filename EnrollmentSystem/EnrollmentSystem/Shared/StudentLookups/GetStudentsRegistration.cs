using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Shared.StudentLookups;

#region Related declarations

public static class GetStudentsRegistration
{
    public static IServiceCollection AddGetStudentsFeature(this IServiceCollection services) => services

        .AddTransient<StudentLookupsGetStudentsService>();
}

#endregion
