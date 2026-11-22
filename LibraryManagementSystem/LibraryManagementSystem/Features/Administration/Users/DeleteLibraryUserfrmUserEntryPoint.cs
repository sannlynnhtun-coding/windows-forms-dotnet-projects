using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmUser
{
    private void btn_delete_Click(object sender, EventArgs e)
    {
        #region btn delete Click

        if (MessageBox.Show(
            "Are you sure you want to delete this user?",
            "Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        var result = deleteUser.DeleteLibraryUser(new(lbl_id.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btn_New_Click(sender, e);

        #endregion
    }
}
