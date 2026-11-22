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
    private void btn_update_Click(object sender, EventArgs e)
    {
        #region btn update Click

        var result = services.GetRequiredService<UsersUpdateUserService>().UpdateUser(
            new(
            lbl_id.Text,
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
