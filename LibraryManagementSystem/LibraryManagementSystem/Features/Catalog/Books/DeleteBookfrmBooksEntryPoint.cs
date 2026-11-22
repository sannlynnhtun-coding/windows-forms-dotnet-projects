using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmBooks
{
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        var result = deleteBook.DeleteBook(new(txtAccessionNo.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnNew_Click(sender, e);

        #endregion
    }
}
