using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.ShowELECTRICINVOICEScreen;

#region Related declarations

public static class ShowELECTRICINVOICEScreenRegistration
{
    public static IServiceCollection AddShowELECTRICINVOICEScreenFeature(this IServiceCollection services) => services.AddTransient<RealEstateManagementSystem.ELECTRICINVOICE>();
}

#endregion
