using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Administration.Users;

namespace InventorySystem;

public partial class frmUsers
{
    private void btn_saveuser_Click(object sender, EventArgs e)
    {
        #region btn saveuser Click

        var result = services.GetRequiredService<UsersCreateUserService>().CreateUser(
            new(
            txt_name.Text,
            txt_username.Text,
            txt_pass.Text,
            cbo_type.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btn_New_Click(sender, e);

        #endregion
    }
}
