using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetSections;

#region Related declarations

public static class GetSectionsRegistration
{
    public static IServiceCollection AddGetSectionsFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmSection>()
        .AddTransient<GetSectionsService>();
}

#endregion
