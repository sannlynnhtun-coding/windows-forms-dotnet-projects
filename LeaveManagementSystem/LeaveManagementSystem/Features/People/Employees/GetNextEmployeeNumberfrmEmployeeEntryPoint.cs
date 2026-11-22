using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Employees;

namespace LeaveManagementSystem;

public partial class frmEmployee
{
    private void btnClear_Click(object sender, EventArgs e)
    {
        #region btn Clear Click

        loading = true;

        emptitle.Text = "Add New Employee";

        this.ClearInputFields();

        var result = services.GetRequiredService<EmployeesGetNextEmployeeNumberService>().GetNextEmployeeNumber(new());

        txtcode.Text = result.IsSuccess ? result.Data.Id : "";

        loading = false;

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
