using System;
using System.Windows.Forms;

namespace InventorySystem;

public partial class frmLogin
{
    private void Button1_Click(object sender, EventArgs e)
    {
        #region Prepare result

        var result = authenticateUser.AuthenticateUser(new(txtusername.Text, txtpass.Text));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;
        }

        #endregion

        #region Enabled menu

        frm.enabled_menu();

        Close();

        #endregion
    }
}
