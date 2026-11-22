using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmUser
{
    private void btn_saveuser_Click(object sender, EventArgs e)
    {
        #region btn saveuser Click

        var result = createUser.CreateLibraryUser(new(txt_name.Text, txt_username.Text, txt_pass.Text, cbo_type.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btn_New_Click(sender, e);

        #endregion
    }
}
