using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.CreateMember;

#region Related declarations

public static class CreateMemberRegistration
{
    public static IServiceCollection AddCreateMemberFeature(this IServiceCollection services) => services.AddTransient<CreateMemberService>();
}

#endregion
