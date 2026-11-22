using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetDashboardStatistics;

#region Data contracts

public sealed record GetDashboardStatisticsRequest();

public sealed record GetDashboardStatisticsResponse(
    int Departments,
    int Employees,
    int Male,
    int Female,
    int Active,
    int OnLeave);

#endregion
