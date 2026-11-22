using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.GetEmployees;

namespace HumanResourceManagementSystem;

public partial class Employee_Details
{
    private void RefreshList()
    {
        #region Refresh List

        var result = services.GetRequiredService<GetEmployeesService>().Execute(new());

        if (result.IsSuccess)
            FormUi.Bind(GridView1, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
