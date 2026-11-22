using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Employees;

namespace LeaveManagementSystem;

public partial class frmListofEmployee
{
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        var result = services.GetRequiredService<EmployeesDeleteEmployeeService>().DeleteEmployee(new(SelectedId));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            frmListofEmployee_Load(sender, e);

        #endregion
    }
}
