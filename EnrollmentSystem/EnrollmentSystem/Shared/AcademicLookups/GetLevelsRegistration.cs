using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Shared.AcademicLookups;

#region Related declarations

public static class GetLevelsRegistration
{
    public static IServiceCollection AddGetLevelsFeature(this IServiceCollection services) => services

        .AddTransient<AcademicLookupsGetLevelsService>();
}

#endregion
