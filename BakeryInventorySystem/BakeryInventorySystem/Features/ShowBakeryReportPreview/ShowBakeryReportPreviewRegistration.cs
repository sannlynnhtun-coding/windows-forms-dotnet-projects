using System;
using System.Data;
using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.ShowBakeryReportPreview;

#region Related declarations

public static class ShowBakeryReportPreviewRegistration
{
    public static IServiceCollection AddShowBakeryReportPreviewFeature(this IServiceCollection services) => services.AddTransient<Func<DataTable, string, BakeryInventorySystem.frmPrint>>(
        sp => (
        table,
        template) => new(
            table,
            template));
}

#endregion
