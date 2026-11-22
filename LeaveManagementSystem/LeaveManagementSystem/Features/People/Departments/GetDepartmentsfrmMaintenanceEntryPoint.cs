using Shared;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Shared.EmploymentLookups;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{
    private void btndeptLoad_Click(object sender, EventArgs e)
    {
        #region btndept Load Click

        var result = services.GetRequiredService<EmploymentLookupsGetDepartmentsService>().GetDepartments(new());

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        dtgdeptlist.BindTable(result.Data.Table);

        dtgdeptlist.HideColumns(0);

        txtdepartment.Clear();

        departmentid = "";

        #endregion
    }
}
