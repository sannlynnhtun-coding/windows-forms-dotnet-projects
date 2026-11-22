using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.Membership.Members;

#region Related declarations

public static class DeleteMemberRegistration
{
    public static IServiceCollection AddDeleteMemberFeature(this IServiceCollection services) => services.AddTransient<MembersDeleteMemberService>();
}

#endregion
