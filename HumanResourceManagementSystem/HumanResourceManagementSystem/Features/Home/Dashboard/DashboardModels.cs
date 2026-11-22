using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.Home.Dashboard;

#region GetDashboardStatistics contracts

public sealed record GetDashboardStatisticsRequest();

public sealed record GetDashboardStatisticsResponse(
    int Departments,
    int Employees,
    int Male,
    int Female,
    int Active,
    int OnLeave);

#endregion
