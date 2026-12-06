using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System;

namespace MemberManagementSystem.Features.Membership.Members;

#region CreateMember contracts

public sealed record CreateMemberRequest(string Firstname, string Lastname, string Address, string Age, string Gender);

public sealed record CreateMemberResponse(long Id);

#endregion

#region DeleteMember contracts

public sealed record DeleteMemberRequest(long Id);

public sealed record DeleteMemberResponse(long Id);

#endregion

#region GetMembers contracts

public sealed record GetMembersRequest;

public sealed record GetMembersItem(
    long Id,
    string Firstname,
    string Lastname,
    string Address,
    string Age,
    string Gender);

public sealed record GetMembersResponse(IReadOnlyList<GetMembersItem> Members);

#endregion

#region UpdateMember contracts

public sealed record UpdateMemberRequest(
    long Id,
    string Firstname,
    string Lastname,
    string Address,
    string Age,
    string Gender);

public sealed record UpdateMemberResponse(long Id);

#endregion
