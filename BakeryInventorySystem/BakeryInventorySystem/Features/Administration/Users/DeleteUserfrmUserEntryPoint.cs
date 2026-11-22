using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.Administration.Users;

namespace BakeryInventorySystem;

public partial class frmUser
{
    private void btndelete_Click(object sender, EventArgs e)
    {
        #region btndelete Click

        var result = services.GetRequiredService<UsersDeleteUserService>().DeleteUser(
            new(
            Convert.ToString(
            dtglist.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnnew_Click(sender, e);

        #endregion
    }
}
