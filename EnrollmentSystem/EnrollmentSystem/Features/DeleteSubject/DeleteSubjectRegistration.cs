using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.DeleteSubject;

#region Related declarations

public static class DeleteSubjectRegistration
{
    public static IServiceCollection AddDeleteSubjectFeature(this IServiceCollection services) => services.AddTransient<DeleteSubjectService>();
}

#endregion
