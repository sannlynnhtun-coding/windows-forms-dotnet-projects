using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Departments;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{
    private void btndeptUpdate_Click(object sender, EventArgs e)
    {
        #region btndept Update Click

        var result = services.GetRequiredService<DepartmentsUpdateDepartmentService>().UpdateDepartment(
            new(
            departmentid,
            txtdepartment.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btndeptLoad_Click(sender, e);

        #endregion
    }
}
