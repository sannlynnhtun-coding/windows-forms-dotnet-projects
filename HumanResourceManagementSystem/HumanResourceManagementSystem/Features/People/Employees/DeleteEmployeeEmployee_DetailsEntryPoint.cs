using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Employees;

namespace HumanResourceManagementSystem;

public partial class Employee_Details
{
    private void btndelete_Click(object sender, EventArgs e)
    {
        #region btndelete Click

        var result = services.GetRequiredService<EmployeesDeleteEmployeeService>().DeleteEmployee(new(txtfind.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
