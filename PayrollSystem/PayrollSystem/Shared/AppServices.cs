using PayrollSystem.Features.Reports.PayrollReports;
using PayrollSystem.Features.Home.Dashboard;
using PayrollSystem.Features.Administration.Users;
using PayrollSystem.Features.People.Employees;
using PayrollSystem.Features.Payroll.PayrollProcessing;
using PayrollSystem.Features.Security.SignIn;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace PayrollSystem.Shared;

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
