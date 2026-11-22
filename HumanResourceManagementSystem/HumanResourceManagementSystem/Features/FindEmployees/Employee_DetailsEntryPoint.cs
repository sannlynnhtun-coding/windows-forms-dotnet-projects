using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.FindEmployees;

namespace HumanResourceManagementSystem;

public partial class Employee_Details
{
    private void txtfind_TextChanged(object sender, EventArgs e)
    {
        #region txtfind Text Changed

        var result = services.GetRequiredService<FindEmployeesService>().Execute(new(txtfind.Text));

        if (result.IsSuccess)
            FormUi.Bind(GridView1, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
