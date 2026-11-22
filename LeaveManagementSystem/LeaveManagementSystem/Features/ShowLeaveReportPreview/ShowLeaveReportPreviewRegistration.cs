using System;
using System.Data;
using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.ShowLeaveReportPreview;

#region Related declarations

public static class ShowLeaveReportPreviewRegistration
{
    public static IServiceCollection AddShowLeaveReportPreviewFeature(this IServiceCollection services) => services.AddTransient<Func<DataTable, string, LeaveManagementSystem.frmPreview>>(
        sp => (
        table,
        template) => new(
            table,
            template));
}

#endregion
