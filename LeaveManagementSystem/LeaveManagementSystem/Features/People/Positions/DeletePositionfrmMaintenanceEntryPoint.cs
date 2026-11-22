using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Positions;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{
    private void npositiondelete_Click(object sender, EventArgs e)
    {
        #region npositiondelete Click

        var result = services.GetRequiredService<PositionsDeletePositionService>().DeletePosition(new(positionID));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnpositionload_Click(sender, e);

        #endregion
    }
}
