using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetLevelSections;

#region Related declarations

public static class GetLevelSectionsRegistration
{
    public static IServiceCollection AddGetLevelSectionsFeature(this IServiceCollection services) => services.AddTransient<GetLevelSectionsService>();
}

#endregion
