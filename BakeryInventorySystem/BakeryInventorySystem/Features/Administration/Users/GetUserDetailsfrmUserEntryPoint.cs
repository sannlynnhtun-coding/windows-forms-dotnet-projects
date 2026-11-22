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
    private void dtglist_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtglist Cell Click

        if (e.RowIndex < 0)
            return;

        var result = services.GetRequiredService<UsersGetUserDetailsService>().GetUserDetails(
            new(
            Convert.ToString(
            dtglist.Rows[e.RowIndex].Cells[0].Value)));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        LBLUSERID.Text = Convert.ToString(row["USERID"]);

        txtname.Text = Convert.ToString(row["U_NAME"]);

        txtusername.Text = Convert.ToString(row["U_UNAME"]);

        txtpass.Clear();

        cbotype.Text = Convert.ToString(row["U_TYPE"]);

        #endregion
    }
}
