using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Employees;

namespace LeaveManagementSystem;

public partial class frmListofEmployee
{
    private void frmListofEmployee_Load(object sender, EventArgs e)
    {
        #region frm Listof Employee Load

        var result = services.GetRequiredService<EmployeesGetEmployeesService>().GetEmployees(new(txtempsearch.Text));

        if (result.IsSuccess)
            dtgemplist.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
