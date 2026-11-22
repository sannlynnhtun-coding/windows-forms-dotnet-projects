using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.CreateUser;

namespace BakeryInventorySystem;

public partial class frmUser
{
    private void CreateUser()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CreateUserService>().Execute(
            new(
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
