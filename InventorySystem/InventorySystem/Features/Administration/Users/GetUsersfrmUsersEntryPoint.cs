using Shared;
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
    private void btn_New_Click(object sender, EventArgs e)
    {
        #region btn New Click

        lbl_id.Text = "id";

        cbo_type.Text = "Administrator";

        Panel1.ClearInputFields();

        var result = services.GetRequiredService<UsersGetUsersService>().GetUsers(new());

        if (result.IsSuccess)
        {
            dtg_listUser.BindTable(result.Data.Table);

            dtg_listUser.HideColumns(0);
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
