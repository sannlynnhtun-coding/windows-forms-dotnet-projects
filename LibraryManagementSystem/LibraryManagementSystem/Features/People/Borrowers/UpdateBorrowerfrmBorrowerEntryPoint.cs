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
    private bool UpdateCurrentBorrower()
    {
        #region Prepare result

        var result = updateBorrower.UpdateBorrower(
            new(
            txt_bid.Text,
            txt_fname.Text,
            txt_lname.Text,
            txt_mname.Text,
            rch_address.Text,
            rdio_female.Checked ? "Female" : "Male",
            txtContact.Text,
            txtCourse.Text,
            txtPhoto.Text,
            Path.GetFileName(PictureBox1.ImageLocation)));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Return operation result

        return result.IsSuccess;

        #endregion
    }
}
