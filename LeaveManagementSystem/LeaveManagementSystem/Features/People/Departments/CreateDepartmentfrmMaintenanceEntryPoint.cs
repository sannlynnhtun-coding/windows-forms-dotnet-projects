using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Departments;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{
    private void btndeptSave_Click(object sender, EventArgs e)
    {
        #region btndept Save Click

        var result = services.GetRequiredService<DepartmentsCreateDepartmentService>().CreateDepartment(
            new(
            txtdepartment.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btndeptLoad_Click(sender, e);

        #endregion
    }
}
