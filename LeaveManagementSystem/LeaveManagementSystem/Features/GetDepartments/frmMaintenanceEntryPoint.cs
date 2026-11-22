using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.GetDepartments;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{
    private void btndeptLoad_Click(object sender, EventArgs e)
    {
        #region btndept Load Click

        var result = services.GetRequiredService<GetDepartmentsService>().Execute(new());

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        FormUi.Bind(dtgdeptlist, result.Data.Table);

        FormUi.Hide(dtgdeptlist, 0);

        txtdepartment.Clear();

        departmentid = "";

        #endregion
    }
}
