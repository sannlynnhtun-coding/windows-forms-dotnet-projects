using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmBorrow
{
    private void btn_Bsave_Click(object sender, EventArgs e)
    {
        #region btn Bsave Click

        var result = borrowBook.BorrowBook(new(txtAccesionNumBorrow.Text, txtBorrowerId.Text, cboPurpose.Text));

        MessageBox.Show(result.Message);

        if (!result.IsSuccess)
            return;

        txtdue.Text = result.Data.DueDate.ToString("yyyy-MM-dd HH:mm:ss");

        btnNew_Click(sender, e);

        #endregion
    }
}
