using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmReturned
{
    private void dtg_RlistReturn_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtg Rlist Return Cell Click

        if (dtg_RlistReturn.CurrentRow == null || dtg_RlistReturn.CurrentRow.IsNewRow)
            return;

        selectedLoan = Convert.ToString(dtg_RlistReturn.CurrentRow.Cells[5].Value);

        var result = getLoan.GetLoanDetails(new(selectedLoan));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtRname.Text = Convert.ToString(row["Firstname"]) + " " + Convert.ToString(row["Lastname"]);

        txtRbookTitle.Text = Convert.ToString(row["BookTitle"]);

        txtRdescription.Text = Convert.ToString(row["BookDesc"]);

        txtRauthor.Text = Convert.ToString(row["Author"]);

        #endregion
    }
}
