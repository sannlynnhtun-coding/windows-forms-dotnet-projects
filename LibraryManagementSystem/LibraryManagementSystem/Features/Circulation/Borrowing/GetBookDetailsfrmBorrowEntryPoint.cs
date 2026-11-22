using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmBorrow
{
    private void txtAccesionNumBorrow_TextChanged(object sender, EventArgs e)
    {
        #region txt Accesion Num Borrow Text Changed

        if (binding)
            return;

        var result = getBook.GetBookDetails(new(txtAccesionNumBorrow.Text));

        if (!result.IsSuccess)
        {
            if (!result.IsNotFound)
                MessageBox.Show(result.Message);

            txtTitle.Clear();

            txtAuthor.Clear();

            txtDatePublish.Clear();

            txtpublisher.Clear();

            txtbooktype.Clear();

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtTitle.Text = Convert.ToString(row["BookTitle"]);

        txtAuthor.Text = Convert.ToString(row["Author"]);

        txtDatePublish.Text = Convert.ToString(row["PublishDate"]);

        txtpublisher.Text = Convert.ToString(row["BookPublisher"]);

        txtbooktype.Text = Convert.ToString(row["BookType"]);

        #endregion
    }
}
