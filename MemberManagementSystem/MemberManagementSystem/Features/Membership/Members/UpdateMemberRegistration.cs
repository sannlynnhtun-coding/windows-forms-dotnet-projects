using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.Membership.Members;

#region Related declarations

public static class UpdateMemberRegistration
{
    public static IServiceCollection AddUpdateMemberFeature(this IServiceCollection services) => services.AddTransient<MembersUpdateMemberService>();
}

#endregion
