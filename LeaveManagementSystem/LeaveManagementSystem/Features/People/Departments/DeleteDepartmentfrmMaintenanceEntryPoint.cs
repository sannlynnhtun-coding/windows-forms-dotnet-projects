using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Departments;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{
    private void btndeptDelete_Click(object sender, EventArgs e)
    {
        #region btndept Delete Click

        var result = services.GetRequiredService<DepartmentsDeleteDepartmentService>().DeleteDepartment(
            new(
            departmentid));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btndeptLoad_Click(sender, e);

        #endregion
    }
}
