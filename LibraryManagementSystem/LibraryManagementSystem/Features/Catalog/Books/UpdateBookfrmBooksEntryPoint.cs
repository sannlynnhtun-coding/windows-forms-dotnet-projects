using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmBooks
{
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        #region btn Update Click

        var result = updateBook.UpdateBook(
            new(
            txtAccessionNo.Text,
            txtTitle.Text,
            txtDesc.Text,
            txtAuthor.Text,
            dtpDatePublish.Value.Date,
            txtPublisher.Text,
            Convert.ToString(cboCategory.SelectedValue),
            txtDeweyDecimal.Text,
            cboType.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnNew_Click(sender, e);

        #endregion
    }
}
