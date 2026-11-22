using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmReport
{
    private void btnTotalbooks_Click(object sender, EventArgs e)
    {
        #region btn Totalbooks Click

        var result = copies.GetBookCopyCountReport(new());

        if (result.IsSuccess)
            Render(result.Data.Table, "NumberofBooks");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
