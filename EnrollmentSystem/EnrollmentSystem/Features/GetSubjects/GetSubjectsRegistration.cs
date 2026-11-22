using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetSubjects;

#region Related declarations

public static class GetSubjectsRegistration
{
    public static IServiceCollection AddGetSubjectsFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmListofSubject>()
        .AddTransient<GetSubjectsService>();
}

#endregion
