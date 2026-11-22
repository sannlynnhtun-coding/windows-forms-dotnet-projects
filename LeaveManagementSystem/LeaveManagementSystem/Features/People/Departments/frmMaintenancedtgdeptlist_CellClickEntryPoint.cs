using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmMaintenance
{

    private string departmentid = "";

    private void dtgdeptlist_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtgdeptlist Cell Click

        if (e.RowIndex < 0)
            return;

        departmentid = Convert.ToString(dtgdeptlist.Rows[e.RowIndex].Cells[0].Value);

        txtdepartment.Text = Convert.ToString(dtgdeptlist.Rows[e.RowIndex].Cells[1].Value);

        #endregion
    }

}
