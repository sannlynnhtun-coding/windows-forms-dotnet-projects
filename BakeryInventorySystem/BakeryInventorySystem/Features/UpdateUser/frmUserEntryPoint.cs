using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.UpdateUser;

namespace BakeryInventorySystem;

public partial class frmUser
{
    private void UpdateUser()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<UpdateUserService>().Execute(
            new(
            LBLUSERID.Text,
            txtname.Text,
            txtusername.Text,
            txtpass.Text,
            cbotype.Text));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            btnnew_Click(this, EventArgs.Empty);

        #endregion
    }
}
