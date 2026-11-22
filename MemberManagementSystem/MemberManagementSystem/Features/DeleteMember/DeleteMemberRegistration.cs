using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.DeleteMember;

#region Related declarations

public static class DeleteMemberRegistration
{
    public static IServiceCollection AddDeleteMemberFeature(this IServiceCollection services) => services.AddTransient<DeleteMemberService>();
}

#endregion
