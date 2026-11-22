using PayrollSystem.Features.ShowPayrollReports;
using PayrollSystem.Features.ShowPayrollDashboard;
using PayrollSystem.Features.UpdateUser;
using PayrollSystem.Features.UpdateEmployee;
using PayrollSystem.Features.SavePayroll;
using PayrollSystem.Features.GetWeeklyPayrollReport;
using PayrollSystem.Features.GetUsers;
using PayrollSystem.Features.GetPayslipReport;
using PayrollSystem.Features.GetPayrollHistory;
using PayrollSystem.Features.GetPayrollEmployee;
using PayrollSystem.Features.GetNextPayrollNumber;
using PayrollSystem.Features.GetEmployees;
using PayrollSystem.Features.GetEmployeeDetails;
using PayrollSystem.Features.DeleteUser;
using PayrollSystem.Features.DeleteEmployee;
using PayrollSystem.Features.CreateUser;
using PayrollSystem.Features.CreateEmployee;
using PayrollSystem.Features.CalculatePayroll;
using PayrollSystem.Features.AuthenticateUser;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace PayrollSystem.Shared;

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

        services.AddSingleton<PayrollSystem.Shared.IDatabaseConnections, PayrollSystem.Shared.DatabaseConnections>();

        services.AddCalculatePayrollFeature();

        services.AddCreateEmployeeFeature();

        services.AddCreateUserFeature();

        services.AddDeleteEmployeeFeature();

        services.AddDeleteUserFeature();

        services.AddGetEmployeeDetailsFeature();

        services.AddGetEmployeesFeature();

        services.AddGetNextPayrollNumberFeature();

        services.AddGetPayrollEmployeeFeature();

        services.AddGetPayrollHistoryFeature();

        services.AddGetPayslipReportFeature();

        services.AddGetUsersFeature();

        services.AddGetWeeklyPayrollReportFeature();

        services.AddSavePayrollFeature();

        services.AddUpdateEmployeeFeature();

        services.AddUpdateUserFeature();

        services.AddShowPayrollDashboardFeature();

        services.AddShowPayrollReportsFeature();

        services.AddAuthenticateUserFeature();

        #endregion

        #region Return operation result

        return services.BuildServiceProvider();

        #endregion
    }
}
