using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Departments;

namespace HumanResourceManagementSystem;

public partial class DepartmentDetails
{
    private void btnfind_Click(object sender, EventArgs e)
    {
        #region btnfind Click

        var result = services.GetRequiredService<DepartmentsGetDepartmentDetailsService>().GetDepartmentDetails(
            new(
            cmbfind.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtdepid.Text = Convert.ToString(row["Dep_Id"]);

        txtdepname.Text = Convert.ToString(row["Dep_Name"]);

        txtdephead.Text = Convert.ToString(row["Dep_Head"]);

        txtdepdsc.Text = Convert.ToString(row["Dep_Description"]);

        #endregion
    }
}
