using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.CreateDepartment;

namespace HumanResourceManagementSystem;

public partial class DepartmentDetails
{
    private void btnadd_Click(object sender, EventArgs e)
    {
        #region btnadd Click

        var result = services.GetRequiredService<CreateDepartmentService>().Execute(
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
