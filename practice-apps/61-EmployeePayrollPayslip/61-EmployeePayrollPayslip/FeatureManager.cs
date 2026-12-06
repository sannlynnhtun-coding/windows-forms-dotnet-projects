using EmployeePayrollPayslip.Features.Enterprise.EmployeePayrollPayslip;
using EmployeePayrollPayslip.Shared.Database;

namespace EmployeePayrollPayslip;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<EmployeePayrollPayslipDatabase>();

        #endregion

        #region EmployeePayrollPayslip workflow

        services.AddTransient<LoginForm>();

        services.AddTransient<EmployeePayrollPayslip.Features.Login.SignIn.LoginSignInService>();

        services.AddTransient<DashboardForm>();

        services.AddTransient<EmployeePayrollPayslip.Features.Home.Overview.HomeShowOverviewService>();

        services.AddTransient<SettingsForm>();

        services.AddTransient<EmployeePayrollPayslipForm>();

        services.AddTransient<HistoryReportForm>();

        services.AddTransient<EmployeePayrollPayslipShowEmployeePayrollPayslipService>();

        services.AddTransient<EmployeePayrollPayslipTask>();

        services.AddTransient<EmployeePayrollPayslipExecuteEmployeePayrollPayslipService>();

        #endregion

        return services;
    }
}
