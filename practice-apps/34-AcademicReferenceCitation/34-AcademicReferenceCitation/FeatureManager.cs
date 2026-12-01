using AcademicReferenceCitation.Features.Education.AcademicReferenceCitation;
using AcademicReferenceCitation.Shared.Database;

namespace AcademicReferenceCitation;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<AcademicReferenceCitationDatabase>();

        #endregion

        #region AcademicReferenceCitation workflow

        services.AddTransient<AcademicReferenceCitationForm>();
        services.AddTransient<AcademicReferenceCitationShowAcademicReferenceCitationService>();
        services.AddTransient<AcademicReferenceCitationTask>();
        services.AddTransient<AcademicReferenceCitationExecuteAcademicReferenceCitationService>();

        #endregion

        return services;
    }
}
