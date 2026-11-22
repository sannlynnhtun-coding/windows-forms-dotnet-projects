using System;
using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.UpdateSubject;

#region Related declarations

public static class UpdateSubjectRegistration
{
    public static IServiceCollection AddUpdateSubjectFeature(this IServiceCollection services) => services
        .AddTransient<Func<string, EnrollmentSystem.frmEditSubject>>(sp => id => new(id, sp))
        .AddTransient<UpdateSubjectService>();
}

#endregion
