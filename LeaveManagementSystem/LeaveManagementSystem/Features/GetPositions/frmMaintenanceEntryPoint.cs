using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.GetPositions;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{
    private void btnpositionload_Click(object sender, EventArgs e)
    {
        #region btnpositionload Click

        var result = services.GetRequiredService<GetPositionsService>().Execute(new());

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        FormUi.Bind(dtglistposition, result.Data.Table);

        FormUi.Hide(dtglistposition, 0);

        txtposition.Clear();

        positionID = "";

        #endregion
    }
}
