using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.GetUsers;

namespace BakeryInventorySystem;

public partial class frmUser
{
    private void RefreshUsers()
    {
        #region Refresh Users

        var result = services.GetRequiredService<GetUsersService>().Execute(new(txtsearch.Text));

        if (result.IsSuccess)
            FormUi.Bind(dtglist, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
