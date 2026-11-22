using HumanResourceManagementSystem.Features.ShowHumanResourceShortcuts;
using HumanResourceManagementSystem.Features.ShowHumanResourceDashboard;
using HumanResourceManagementSystem.Features.ShowUserEditor;
using HumanResourceManagementSystem.Features.GetEmployeeReport;
using HumanResourceManagementSystem.Features.GetPaymentReport;
using HumanResourceManagementSystem.Features.GetDashboardStatistics;
using HumanResourceManagementSystem.Features.BackupDatabase;
using HumanResourceManagementSystem.Features.GetEmployeeChoices;
using HumanResourceManagementSystem.Features.GetDepartmentChoices;
using HumanResourceManagementSystem.Features.GetNextAttendanceNumber;
using HumanResourceManagementSystem.Features.GetNextLeaveNumber;
using HumanResourceManagementSystem.Features.CalculatePayment;
using HumanResourceManagementSystem.Features.CreateEmployee;
using HumanResourceManagementSystem.Features.UpdateEmployee;
using HumanResourceManagementSystem.Features.DeleteEmployee;
using HumanResourceManagementSystem.Features.GetEmployeeDetails;
using HumanResourceManagementSystem.Features.GetEmployees;
using HumanResourceManagementSystem.Features.FindEmployees;
using HumanResourceManagementSystem.Features.CreateDepartment;
using HumanResourceManagementSystem.Features.UpdateDepartment;
using HumanResourceManagementSystem.Features.DeleteDepartment;
using HumanResourceManagementSystem.Features.GetDepartmentDetails;
using HumanResourceManagementSystem.Features.GetDepartments;
using HumanResourceManagementSystem.Features.FindDepartments;
using HumanResourceManagementSystem.Features.CreateAttendance;
using HumanResourceManagementSystem.Features.UpdateAttendance;
using HumanResourceManagementSystem.Features.DeleteAttendance;
using HumanResourceManagementSystem.Features.GetAttendanceDetails;
using HumanResourceManagementSystem.Features.GetAttendance;
using HumanResourceManagementSystem.Features.CreateJobHistory;
using HumanResourceManagementSystem.Features.UpdateJobHistory;
using HumanResourceManagementSystem.Features.DeleteJobHistory;
using HumanResourceManagementSystem.Features.GetJobHistoryDetails;
using HumanResourceManagementSystem.Features.GetJobHistory;
using HumanResourceManagementSystem.Features.CreateLeave;
using HumanResourceManagementSystem.Features.UpdateLeave;
using HumanResourceManagementSystem.Features.DeleteLeave;
using HumanResourceManagementSystem.Features.GetLeaveDetails;
using HumanResourceManagementSystem.Features.GetLeaves;
using HumanResourceManagementSystem.Features.FindLeaves;
using HumanResourceManagementSystem.Features.CreatePayment;
using HumanResourceManagementSystem.Features.UpdatePayment;
using HumanResourceManagementSystem.Features.DeletePayment;
using HumanResourceManagementSystem.Features.GetPaymentDetails;
using HumanResourceManagementSystem.Features.GetEmployeePayDetails;
using HumanResourceManagementSystem.Features.GetPayments;
using HumanResourceManagementSystem.Features.FindPayments;
using HumanResourceManagementSystem.Features.CreateUser;
using HumanResourceManagementSystem.Features.UpdateUser;
using HumanResourceManagementSystem.Features.GetUserDetails;
using HumanResourceManagementSystem.Features.AuthenticateUser;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace HumanResourceManagementSystem.Shared;

internal static class AppServices
{
    private static readonly Lazy<ServiceProvider> provider = new(CreateProvider);

    internal static ServiceProvider Provider => provider.Value;

    private static ServiceProvider CreateProvider()
    {
        #region Prepare operation data

        var services = new ServiceCollection();

        #endregion

        #region Apply operation changes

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
