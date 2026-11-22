using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmOverdue
{
    private void dtgPenalties_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtg Penalties Cell Click

        if (dtgPenalties.CurrentRow == null || dtgPenalties.CurrentRow.IsNewRow)
            return;

        selectedLoan = Convert.ToString(dtgPenalties.CurrentRow.Cells[5].Value);

        var result = getDuration.GetLoanOverdueDuration(new(selectedLoan));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        txtOverdueTime.Text = result.Data.Duration.ToString();

        txttothours.Text = result.Data.Hours.ToString();

        Recalculate();

        #endregion
    }
}
