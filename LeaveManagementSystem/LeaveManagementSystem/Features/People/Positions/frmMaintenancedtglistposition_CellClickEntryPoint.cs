using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{

    private string positionID = "";

    private void dtglistposition_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtglistposition Cell Click

        if (e.RowIndex < 0)
            return;

        positionID = Convert.ToString(dtglistposition.Rows[e.RowIndex].Cells[0].Value);

        txtposition.Text = Convert.ToString(dtglistposition.Rows[e.RowIndex].Cells[1].Value);

        #endregion
    }

}
