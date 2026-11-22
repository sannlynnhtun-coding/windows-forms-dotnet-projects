using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.CreateSubject;

#region Related declarations

public static class CreateSubjectRegistration
{
    public static IServiceCollection AddCreateSubjectFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmSubjects>()
        .AddTransient<CreateSubjectService>();
}

#endregion
