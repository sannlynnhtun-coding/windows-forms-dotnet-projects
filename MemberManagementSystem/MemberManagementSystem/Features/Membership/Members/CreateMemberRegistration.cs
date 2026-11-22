using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.Membership.Members;

#region Related declarations

public static class CreateMemberRegistration
{
    public static IServiceCollection AddCreateMemberFeature(this IServiceCollection services) => services.AddTransient<MembersCreateMemberService>();
}

#endregion
