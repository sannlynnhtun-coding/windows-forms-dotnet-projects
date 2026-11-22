using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_user
{
    private void btnMUdel_Click(object sender, EventArgs e)
    {
        #region btn MUdel Click

        var result = deleteUser.Execute(new(Convert.ToString(dtg_userList.CurrentRow?.Cells[0].Value)));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            frm_user_Load(sender, e);

        #endregion
    }
}
