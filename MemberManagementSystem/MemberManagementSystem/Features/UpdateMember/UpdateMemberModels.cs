using System;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.UpdateMember;

#region Data contracts

public sealed record UpdateMemberRequest(
    long Id,
    string Firstname,
    string Lastname,
    string Address,
    string Age,
    string Gender);

public sealed record UpdateMemberResponse(long Id);

#endregion
