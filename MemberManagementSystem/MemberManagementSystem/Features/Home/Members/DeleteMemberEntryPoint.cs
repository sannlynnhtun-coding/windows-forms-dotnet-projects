using System;
using System.Windows.Forms;

namespace MemberManagementSystem;

public partial class Main
{
    private void Delete(object sender, EventArgs e)
    {
        #region Validate input

        if (MessageBox.Show(
            "Do you want to delete this record?",
            "Warning",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        #endregion

        #region Prepare result

        var result = deleteMember.DeleteMember(new(id));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Check operation result

        if (!result.IsSuccess)
            return;

        #endregion

        #region Apply operation changes

        Clear(sender, e);

        ReadData();

        dataGridView1.ClearSelection();

        dataGridView1.CurrentCell = null;

        #endregion
    }
}
