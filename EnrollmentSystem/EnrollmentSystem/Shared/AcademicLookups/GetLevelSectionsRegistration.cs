using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Shared.AcademicLookups;

#region Related declarations

public static class GetLevelSectionsRegistration
{
    public static IServiceCollection AddGetLevelSectionsFeature(this IServiceCollection services) => services.AddTransient<AcademicLookupsGetLevelSectionsService>();
}

#endregion
