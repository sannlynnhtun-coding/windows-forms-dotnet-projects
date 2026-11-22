using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.People.Positions;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{
    private void npositionupdate_Click(object sender, EventArgs e)
    {
        #region npositionupdate Click

        var result = services.GetRequiredService<PositionsUpdatePositionService>().UpdatePosition(
            new(
            positionID,
            txtposition.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnpositionload_Click(sender, e);

        #endregion
    }
}
