using LeaveManagementSystem.Shared.EmploymentLookups;
using Shared;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Positions;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{
    private void btnpositionload_Click(object sender, EventArgs e)
    {
        #region btnpositionload Click

        var result = services.GetRequiredService<EmploymentLookupsGetPositionsService>().GetPositions(new());

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        dtglistposition.BindTable(result.Data.Table);

        dtglistposition.HideColumns(0);

        txtposition.Clear();

        positionID = "";

        #endregion
    }
}
