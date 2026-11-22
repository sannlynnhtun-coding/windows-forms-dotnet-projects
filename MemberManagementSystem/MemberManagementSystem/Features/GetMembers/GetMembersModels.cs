using System;
using System.Collections.Generic;
using MemberManagementSystem.Shared;
using Microsoft.Extensions.DependencyInjection;


namespace MemberManagementSystem.Features.GetMembers;

#region Data contracts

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
