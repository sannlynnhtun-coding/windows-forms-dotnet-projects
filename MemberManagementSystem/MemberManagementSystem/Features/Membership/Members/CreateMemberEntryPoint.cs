using System;
using System.Windows.Forms;

namespace MemberManagementSystem;

public partial class Main
{
    private void Add(object sender, EventArgs e)
    {
        #region Prepare result

        var result = createMember.CreateMember(
            new(
            txt_firstname.Text,
            txt_lastname.Text,
            txt_address.Text,
            txt_age.Text,
            Convert.ToString(cbox_gender.SelectedItem)));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Check operation result

        if (!result.IsSuccess)
            return;

        #endregion

        #region Apply operation changes

        ClearInputs();

        ReadData();

        dataGridView1.ClearSelection();

        #endregion
    }
}
