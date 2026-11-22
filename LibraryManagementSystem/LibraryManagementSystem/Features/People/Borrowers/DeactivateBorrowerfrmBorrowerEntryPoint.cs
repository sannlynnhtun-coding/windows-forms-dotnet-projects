using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmBorrower
{
    private void btn_delete_Click(object sender, EventArgs e)
    {
        #region btn delete Click

        if (MessageBox.Show(
            "Are you sure you want to delete this borrower?",
            "Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        var result = deactivateBorrower.DeactivateBorrower(new(txt_bid.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btn_New_Click(sender, e);

        #endregion
    }
}
