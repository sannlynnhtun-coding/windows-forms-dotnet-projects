using ApartmentTenantRent.Features.Hospitality.ApartmentTenantRent;
using ApartmentTenantRent.Shared.Database;

namespace ApartmentTenantRent;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<ApartmentTenantRentDatabase>();

        #endregion

        #region ApartmentTenantRent workflow

        services.AddTransient<ApartmentTenantRentForm>();
        services.AddTransient<ApartmentTenantRentShowApartmentTenantRentService>();
        services.AddTransient<ApartmentTenantRentTask>();
        services.AddTransient<ApartmentTenantRentExecuteApartmentTenantRentService>();

        #endregion

        return services;
    }
}
