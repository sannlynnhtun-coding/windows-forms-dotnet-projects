using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.GetUsers;

namespace InventorySystem;

public partial class frmUsers
{
    private void btn_New_Click(object sender, EventArgs e)
    {
        #region btn New Click

        lbl_id.Text = "id";

        cbo_type.Text = "Administrator";

        FormUi.Clear(Panel1);

        var result = services.GetRequiredService<GetUsersService>().Execute(new());

        if (result.IsSuccess)
        {
            FormUi.Bind(dtg_listUser, result.Data.Table);

            FormUi.Hide(dtg_listUser, 0);
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
