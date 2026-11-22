using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Departments;

namespace HumanResourceManagementSystem;

public partial class DepartmentDetails
{
    private void btnupdate_Click(object sender, EventArgs e)
    {
        #region btnupdate Click

        var result = services.GetRequiredService<DepartmentsUpdateDepartmentService>().UpdateDepartment(
            new(
            txtdepid.Text,
            txtdepname.Text,
            txtdephead.Text,
            txtdepdsc.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
