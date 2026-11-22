using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.GetEmployees;

namespace LeaveManagementSystem;

public partial class frmListofEmployee
{
    private void frmListofEmployee_Load(object sender, EventArgs e)
    {
        #region frm Listof Employee Load

        var result = services.GetRequiredService<GetEmployeesService>().Execute(new(txtempsearch.Text));

        if (result.IsSuccess)
            FormUi.Bind(dtgemplist, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
