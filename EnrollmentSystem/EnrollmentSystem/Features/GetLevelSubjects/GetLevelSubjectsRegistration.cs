using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetLevelSubjects;

#region Related declarations

public static class GetLevelSubjectsRegistration
{
    public static IServiceCollection AddGetLevelSubjectsFeature(this IServiceCollection services) => services.AddTransient<GetLevelSubjectsService>();
}

#endregion
