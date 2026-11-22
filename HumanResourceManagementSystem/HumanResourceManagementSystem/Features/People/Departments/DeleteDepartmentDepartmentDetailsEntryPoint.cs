using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Departments;

namespace HumanResourceManagementSystem;

public partial class DepartmentDetails
{
    private void btndelete_Click(object sender, EventArgs e)
    {
        #region btndelete Click

        var result = services.GetRequiredService<DepartmentsDeleteDepartmentService>().DeleteDepartment(
            new(
            txtdepid.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            RefreshList();

        #endregion
    }
}
