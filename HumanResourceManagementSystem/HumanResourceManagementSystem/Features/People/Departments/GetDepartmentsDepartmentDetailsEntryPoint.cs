using Shared;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.People.Departments;

namespace HumanResourceManagementSystem;

public partial class DepartmentDetails
{
    private void RefreshList()
    {
        #region Prepare result

        var result = services.GetRequiredService<DepartmentsGetDepartmentsService>().GetDepartments(new());

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            GridView1.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
