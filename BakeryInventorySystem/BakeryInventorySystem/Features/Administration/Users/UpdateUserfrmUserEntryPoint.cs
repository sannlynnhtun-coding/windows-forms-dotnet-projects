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
    private void UpdateUser()
    {
        #region Prepare result

        var result = services.GetRequiredService<UsersUpdateUserService>().UpdateUser(
            new(
            LBLUSERID.Text,
            txtname.Text,
            txtusername.Text,
            txtpass.Text,
            cbotype.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            btnnew_Click(this, EventArgs.Empty);

        #endregion
    }
}
