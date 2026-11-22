using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.FindReportEmployees;

namespace LeaveManagementSystem;

public partial class frmReports
{
    private void txtsearch_TextChanged(object sender, EventArgs e)
    {
        #region txtsearch Text Changed

        string field = cboCategory.Text == "First Name" ? "FirstName" : cboCategory.Text == "Last Name" ? "LastName" : "Id";
        var result = services.GetRequiredService<FindReportEmployeesService>().Execute(new(field, txtsearch.Text));

        if (result.IsSuccess)
            FormUi.Bind(dtglist, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
