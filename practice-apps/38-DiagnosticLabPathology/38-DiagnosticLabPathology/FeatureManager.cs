using DiagnosticLabPathology.Features.Healthcare.DiagnosticLabPathology;
using DiagnosticLabPathology.Shared.Database;

namespace DiagnosticLabPathology;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<DiagnosticLabPathologyDatabase>();

        #endregion

        #region DiagnosticLabPathology workflow

        services.AddTransient<DiagnosticLabPathologyForm>();
        services.AddTransient<DiagnosticLabPathologyShowDiagnosticLabPathologyService>();
        services.AddTransient<DiagnosticLabPathologyTask>();
        services.AddTransient<DiagnosticLabPathologyExecuteDiagnosticLabPathologyService>();

        #endregion

        return services;
    }
}
