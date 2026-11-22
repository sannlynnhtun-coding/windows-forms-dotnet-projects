using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Administration.Users;

namespace EnrollmentSystem;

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

        lblId.Text = Convert.ToString(row["ACCOUNT_ID"]);

        txtName.Text = Convert.ToString(row["ACCOUNT_NAME"]);

        txtUname.Text = Convert.ToString(row["ACCOUNT_USERNAME"]);

        cboType.Text = Convert.ToString(row["ACCOUNT_TYPE"]);

        txtPass.Clear();

        #endregion
    }
}
