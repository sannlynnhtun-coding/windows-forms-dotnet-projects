using LeaveManagementSystem.Features.ShowLeaveDashboard;
using LeaveManagementSystem.Features.ShowLeaveReportPreview;
using LeaveManagementSystem.Features.ApplyLeave;
using LeaveManagementSystem.Features.DeleteUser;
using LeaveManagementSystem.Features.UpdateUser;
using LeaveManagementSystem.Features.CreateUser;
using LeaveManagementSystem.Features.DeleteDepartment;
using LeaveManagementSystem.Features.UpdateDepartment;
using LeaveManagementSystem.Features.CreateDepartment;
using LeaveManagementSystem.Features.DeletePosition;
using LeaveManagementSystem.Features.UpdatePosition;
using LeaveManagementSystem.Features.CreatePosition;
using LeaveManagementSystem.Features.DeleteEmployee;
using LeaveManagementSystem.Features.UpdateEmployee;
using LeaveManagementSystem.Features.CreateEmployee;
using LeaveManagementSystem.Features.GetNextLeaveNumber;
using LeaveManagementSystem.Features.GetNextUserNumber;
using LeaveManagementSystem.Features.GetNextEmployeeNumber;
using LeaveManagementSystem.Features.FindReportEmployees;
using LeaveManagementSystem.Features.GetEmployeeLeaveReport;
using LeaveManagementSystem.Features.GetAllEmployeesReport;
using LeaveManagementSystem.Features.GetSelectedEmployeeReport;
using LeaveManagementSystem.Features.GetLeaveHistory;
using LeaveManagementSystem.Features.GetUserDetails;
using LeaveManagementSystem.Features.GetUsers;
using LeaveManagementSystem.Features.GetPositions;
using LeaveManagementSystem.Features.GetDepartments;
using LeaveManagementSystem.Features.GetLeaveApplicants;
using LeaveManagementSystem.Features.GetLeaveEmployee;
using LeaveManagementSystem.Features.GetEmployeeDetails;
using LeaveManagementSystem.Features.GetEmployees;
using LeaveManagementSystem.Features.AuthenticateUser;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveManagementSystem.Shared;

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

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddSingleton<LeaveManagementSystem.Shared.IDatabaseConnections, LeaveManagementSystem.Shared.DatabaseConnections>();

        services.AddGetEmployeesFeature();

        services.AddGetEmployeeDetailsFeature();

        services.AddGetLeaveEmployeeFeature();

        services.AddGetLeaveApplicantsFeature();

        services.AddGetDepartmentsFeature();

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
