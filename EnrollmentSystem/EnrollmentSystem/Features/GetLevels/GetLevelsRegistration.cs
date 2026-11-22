using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.GetLevels;

#region Related declarations

public static class GetLevelsRegistration
{
    public static IServiceCollection AddGetLevelsFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmLevel>()
        .AddTransient<GetLevelsService>();
}

#endregion
