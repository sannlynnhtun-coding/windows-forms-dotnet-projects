using HumanResourceManagementSystem.Features.Home.Dashboard;
using HumanResourceManagementSystem.Features.Administration.Users;
using HumanResourceManagementSystem.Features.Reports.EmployeeReports;
using HumanResourceManagementSystem.Features.Reports.PaymentReports;
using HumanResourceManagementSystem.Features.Administration.DatabaseBackup;
using HumanResourceManagementSystem.Shared.EmploymentLookups;
using HumanResourceManagementSystem.Features.People.Attendance;
using HumanResourceManagementSystem.Features.Leave.LeaveRecords;
using HumanResourceManagementSystem.Features.Payroll.Payments;
using HumanResourceManagementSystem.Features.People.Employees;
using HumanResourceManagementSystem.Features.People.Departments;
using HumanResourceManagementSystem.Features.People.JobHistory;
using HumanResourceManagementSystem.Features.Security.SignIn;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace HumanResourceManagementSystem.Shared;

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

        services.AddSingleton<HumanResourceManagementSystem.Shared.IDatabaseConnections, HumanResourceManagementSystem.Shared.DatabaseConnections>();

        services.AddCreateEmployeeFeature();

        services.AddUpdateEmployeeFeature();

        services.AddDeleteEmployeeFeature();

        services.AddGetEmployeeDetailsFeature();

        services.AddGetEmployeesFeature();

        services.AddFindEmployeesFeature();

        services.AddCreateDepartmentFeature();

        services.AddUpdateDepartmentFeature();

        services.AddDeleteDepartmentFeature();

        services.AddGetDepartmentDetailsFeature();

        services.AddGetDepartmentsFeature();

        services.AddFindDepartmentsFeature();

        services.AddCreateAttendanceFeature();

        services.AddUpdateAttendanceFeature();

        services.AddDeleteAttendanceFeature();

        services.AddGetAttendanceDetailsFeature();

        services.AddGetAttendanceFeature();

        services.AddCreateJobHistoryFeature();

        services.AddUpdateJobHistoryFeature();

        services.AddDeleteJobHistoryFeature();

        services.AddGetJobHistoryDetailsFeature();

        services.AddGetJobHistoryFeature();

        services.AddCreateLeaveFeature();

        services.AddUpdateLeaveFeature();

        services.AddDeleteLeaveFeature();

        services.AddGetLeaveDetailsFeature();

        services.AddGetLeavesFeature();

        services.AddFindLeavesFeature();

        services.AddCreatePaymentFeature();

        services.AddUpdatePaymentFeature();

        services.AddDeletePaymentFeature();

        services.AddGetPaymentDetailsFeature();

        services.AddGetEmployeePayDetailsFeature();

        services.AddGetPaymentsFeature();

        services.AddFindPaymentsFeature();

        services.AddCreateUserFeature();

        services.AddUpdateUserFeature();

        services.AddGetUserDetailsFeature();

        services.AddGetEmployeeChoicesFeature();

        services.AddGetDepartmentChoicesFeature();

        services.AddGetNextAttendanceNumberFeature();

        services.AddGetNextLeaveNumberFeature();

        services.AddCalculatePaymentFeature();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddGetEmployeeReportFeature();

        services.AddGetPaymentReportFeature();

        services.AddGetDashboardStatisticsFeature();

        services.AddBackupDatabaseFeature();

        services.AddShowUserEditorFeature();

        services.AddShowHumanResourceDashboardFeature();

        services.AddShowHumanResourceShortcutsFeature();

        services.AddAuthenticateUserFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
