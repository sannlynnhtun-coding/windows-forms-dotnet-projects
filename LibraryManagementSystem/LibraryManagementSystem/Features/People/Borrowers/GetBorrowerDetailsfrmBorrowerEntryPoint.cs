using Shared;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmBorrower
{
    private void txt_bid_TextChanged(object sender, EventArgs e)
    {
        #region txt bid Text Changed

        if (binding)
            return;

        var result = getBorrower.GetBorrowerDetails(new(txt_bid.Text));

        existing = result.IsSuccess;

        btn_delete.Enabled = existing;

        if (!result.IsSuccess)
        {
            if (!result.IsNotFound)
                MessageBox.Show(result.Message);

            clearme();

            return;
        }

        var row = result.Data.Table.Rows[0];

        txt_fname.Text = Convert.ToString(row["Firstname"]);

        txt_lname.Text = Convert.ToString(row["Lastname"]);

        txt_mname.Text = Convert.ToString(row["MiddleName"]);

        rch_address.Text = Convert.ToString(row["Address"]);

        txtContact.Text = Convert.ToString(row["ContactNo"]);

        txtCourse.Text = Convert.ToString(row["CourseYear"]);

        string photo = Path.GetFileName(Convert.ToString(row["BorrowerPhoto"]));

        PictureBox1.ImageLocation = photo.IsNullOrZeroLength() ? string.Empty : Path.Combine(
            AppContext.BaseDirectory,
            "BorrowerPhoto",
            photo);

        txtPhoto.Clear();

        rdio_female.Checked = Convert.ToString(row["Sex"]) == "Female";

        rdio_male.Checked = !rdio_female.Checked;

        #endregion
    }
}
