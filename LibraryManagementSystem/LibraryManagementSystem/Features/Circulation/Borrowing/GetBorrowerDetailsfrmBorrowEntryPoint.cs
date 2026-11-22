using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmBorrow
{
    private void txtBorrowerId_TextChanged(object sender, EventArgs e)
    {
        #region txt Borrower Id Text Changed

        if (binding)
            return;

        var result = getBorrower.GetBorrowerDetails(new(txtBorrowerId.Text));

        if (!result.IsSuccess)
        {
            if (!result.IsNotFound)
                MessageBox.Show(result.Message);

            txtName.Clear();

            txtCourse.Clear();

            return;
        }

        var row = result.Data.Table.Rows[0];

        txtName.Text = Convert.ToString(row["Firstname"]) + " " + Convert.ToString(row["Lastname"]);

        txtCourse.Text = Convert.ToString(row["CourseYear"]);

        #endregion
    }
}
