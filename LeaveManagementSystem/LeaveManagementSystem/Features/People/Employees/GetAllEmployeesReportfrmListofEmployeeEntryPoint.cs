using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Employees;

namespace LeaveManagementSystem;

public partial class frmListofEmployee
{
    private void btnPrintAll_Click(object sender, EventArgs e)
    {
        #region btn Print All Click

        var result = services.GetRequiredService<EmployeesGetAllEmployeesReportService>().GetAllEmployeesReport(new());

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        using var form = services.GetRequiredService<Func<DataTable, string, frmPreview>>()(
            result.Data.Table,
            "allemployees");

        form.ShowDialog(this);

        #endregion
    }
}
