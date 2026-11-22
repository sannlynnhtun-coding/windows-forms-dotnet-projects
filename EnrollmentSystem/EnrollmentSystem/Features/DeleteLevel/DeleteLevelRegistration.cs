using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.DeleteLevel;

#region Related declarations

public static class DeleteLevelRegistration
{
    public static IServiceCollection AddDeleteLevelFeature(this IServiceCollection services) => services.AddTransient<DeleteLevelService>();
}

#endregion
