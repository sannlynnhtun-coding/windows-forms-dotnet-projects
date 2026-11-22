using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmBooks
{
    private void txtAccessionNo_TextChanged(object sender, EventArgs e)
    {
        #region txt Accession No Text Changed

        if (binding)
            return;

        var result = getBook.GetBookDetails(new(txtAccessionNo.Text));

        if (!result.IsSuccess)
        {
            if (!result.IsNotFound)
                MessageBox.Show(result.Message);

            txtTitle.Clear();

            txtDesc.Clear();

            txtAuthor.Clear();

            txtPublisher.Clear();

            cboType.Text = "Unknown";

            dtpDatePublish.Value = DateTime.Today;

            btnUpdate.Enabled = false;

            btnSave.Enabled = true;

            btnDelete.Enabled = false;

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtTitle.Text = Convert.ToString(row["BookTitle"]);

        txtDesc.Text = Convert.ToString(row["BookDesc"]);

        txtAuthor.Text = Convert.ToString(row["Author"]);

        if (row["PublishDate"] is DateTime published)
            dtpDatePublish.Value = published;

        txtPublisher.Text = Convert.ToString(row["BookPublisher"]);

        cboCategory.SelectedValue = row["CategoryId"];

        cboType.Text = Convert.ToString(row["BookType"]);

        txtDeweyDecimal.Text = Convert.ToString(row["DeweyDecimal"]);

        btnUpdate.Enabled = true;

        btnSave.Enabled = false;

        btnDelete.Enabled = true;

        #endregion
    }
}
