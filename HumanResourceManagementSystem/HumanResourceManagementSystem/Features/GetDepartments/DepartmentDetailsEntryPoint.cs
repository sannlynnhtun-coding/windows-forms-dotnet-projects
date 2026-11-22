using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.GetDepartments;

namespace HumanResourceManagementSystem;

public partial class DepartmentDetails
{
    private void RefreshList()
    {
        #region Prepare result

        var result = services.GetRequiredService<GetDepartmentsService>().Execute(new());

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            FormUi.Bind(GridView1, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
