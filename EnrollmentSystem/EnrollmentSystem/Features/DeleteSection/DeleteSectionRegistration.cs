using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.DeleteSection;

#region Related declarations

public static class DeleteSectionRegistration
{
    public static IServiceCollection AddDeleteSectionFeature(this IServiceCollection services) => services.AddTransient<DeleteSectionService>();
}

#endregion
