using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.DeleteStudent;

#region Related declarations

public static class DeleteStudentRegistration
{
    public static IServiceCollection AddDeleteStudentFeature(this IServiceCollection services) => services.AddTransient<DeleteStudentService>();
}

#endregion
