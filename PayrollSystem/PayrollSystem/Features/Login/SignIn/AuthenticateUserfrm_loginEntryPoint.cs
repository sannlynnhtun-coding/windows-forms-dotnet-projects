using System;
using System.Windows.Forms;

namespace PayrollSystem;

public partial class frm_login
{
    private void btn_login_Click(object sender, EventArgs e)
    {
        #region btn login Click

        var result = authenticateUser.AuthenticateUser(new(txt_username.Text, txt_password.Text));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        frm.enable_menu();

        Close();

        #endregion
    }
}
