using LeaveManagementSystem.Features.Administration.Maintenance;
using LeaveManagementSystem.Features.Home.Dashboard;
using LeaveManagementSystem.Shared.ReportPresentation;
using LeaveManagementSystem.Features.Leave.LeaveApplications;
using LeaveManagementSystem.Features.Administration.Users;
using LeaveManagementSystem.Features.People.Departments;
using LeaveManagementSystem.Features.People.Positions;
using LeaveManagementSystem.Features.People.Employees;
using LeaveManagementSystem.Features.Reports.LeaveReports;
using LeaveManagementSystem.Features.Leave.LeaveHistory;
using LeaveManagementSystem.Shared.EmploymentLookups;
using LeaveManagementSystem.Features.Security.SignIn;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveManagementSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare services

        var services = new ServiceCollection();

        #endregion

        #region Add singleton

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddSingleton<LeaveManagementSystem.Shared.IDatabaseConnections, LeaveManagementSystem.Shared.DatabaseConnections>();

        services.AddGetEmployeesFeature();

        services.AddGetEmployeeDetailsFeature();

        services.AddGetLeaveEmployeeFeature();

        services.AddGetLeaveApplicantsFeature();

        services.AddGetDepartmentsFeature();

        services.AddMaintenanceScreen();

        services.AddGetPositionsFeature();

        services.AddGetUsersFeature();

        services.AddGetUserDetailsFeature();

        services.AddGetLeaveHistoryFeature();

        services.AddGetSelectedEmployeeReportFeature();

        services.AddGetAllEmployeesReportFeature();

        services.AddGetEmployeeLeaveReportFeature();

        services.AddFindReportEmployeesFeature();

        services.AddGetNextEmployeeNumberFeature();

        services.AddGetNextUserNumberFeature();

        services.AddGetNextLeaveNumberFeature();

        services.AddCreateEmployeeFeature();

        services.AddUpdateEmployeeFeature();

        services.AddDeleteEmployeeFeature();

        services.AddCreatePositionFeature();

        services.AddUpdatePositionFeature();

        services.AddDeletePositionFeature();

        services.AddCreateDepartmentFeature();

        services.AddUpdateDepartmentFeature();

        services.AddDeleteDepartmentFeature();

        services.AddCreateUserFeature();

        services.AddUpdateUserFeature();

        services.AddDeleteUserFeature();

        services.AddApplyLeaveFeature();

        services.AddShowLeaveReportPreviewFeature();

        services.AddShowLeaveDashboardFeature();

        services.AddAuthenticateUserFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
