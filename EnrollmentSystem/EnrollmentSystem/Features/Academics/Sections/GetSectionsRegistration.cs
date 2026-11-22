using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Academics.Sections;

#region Related declarations

public static class GetSectionsRegistration
{
    public static IServiceCollection AddGetSectionsFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmSection>()
        .AddTransient<SectionsGetSectionsService>();
}

#endregion
