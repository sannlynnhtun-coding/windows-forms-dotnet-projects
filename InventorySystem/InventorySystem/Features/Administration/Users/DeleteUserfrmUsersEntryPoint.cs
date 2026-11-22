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
    private void btn_delete_Click(object sender, EventArgs e)
    {
        #region btn delete Click

        var result = services.GetRequiredService<UsersDeleteUserService>().DeleteUser(new(lbl_id.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btn_New_Click(sender, e);

        #endregion
    }
}
