using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.GetBorrowers;
using LibraryManagementSystem.Features.GetBorrowerDetails;
using LibraryManagementSystem.Features.CreateBorrower;
using LibraryManagementSystem.Features.UpdateBorrower;
using LibraryManagementSystem.Features.DeactivateBorrower;

namespace LibraryManagementSystem;

public partial class frmBorrower : Form
{
    private readonly GetBorrowersService getBorrowers;

    private readonly GetBorrowerDetailsService getBorrower;

    private readonly CreateBorrowerService createBorrower;

    private readonly UpdateBorrowerService updateBorrower;

    private readonly DeactivateBorrowerService deactivateBorrower;

    private string[] ids = [];

    private int inc;

    private bool binding = true, existing;

    public frmBorrower() : this(AppServices.Provider)
    {
    }

    public frmBorrower(IServiceProvider services)
    {
        #region Initialize frm Borrower

        getBorrowers = services.GetRequiredService<GetBorrowersService>();

        getBorrower = services.GetRequiredService<GetBorrowerDetailsService>();

        createBorrower = services.GetRequiredService<CreateBorrowerService>();

        updateBorrower = services.GetRequiredService<UpdateBorrowerService>();

        deactivateBorrower = services.GetRequiredService<DeactivateBorrowerService>();

        InitializeComponent();

        binding = false;

        #endregion
    }

    private void navigate_records(int index)
    {
        #region navigate records

        if (ids.Length == 0)
            return;

        inc = Math.Clamp(index, 0, ids.Length - 1);

        txt_bid.Text = ids[inc];

        #endregion
    }

    private void btn_New_Click(object sender, EventArgs e)
    {
        #region btn New Click

        binding = true;

        try
        {
            FormUi.Clear(this);

            PictureBox1.ImageLocation = string.Empty;
        }
        finally
        {
            binding = false;
        }

        existing = false;

        btn_delete.Enabled = false;

        inc = 0;

        var result = getBorrowers.Execute(new());

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        FormUi.Bind(dtg_ABorrowLists, result.Data.Table);

        ids = result.Data.Table.Rows.Cast<DataRow>().Select(row => Convert.ToString(row["BorrowerId"])).ToArray();

        #endregion
    }

    private void frmBorrower_Load(object sender, EventArgs e) => btn_New_Click(sender, e);

    private void clearme()
    {
        #region Apply operation changes

        txt_fname.Clear();

        txt_lname.Clear();

        txt_mname.Clear();

        rch_address.Clear();

        txtContact.Clear();

        txtCourse.Clear();

        txtPhoto.Clear();

        PictureBox1.ImageLocation = string.Empty;

        #endregion
    }

    private void btn_save_Click(object sender, EventArgs e)
    {
        #region btn save Click

        bool success = existing ? UpdateCurrentBorrower() : CreateCurrentBorrower();

        if (success)
            btn_New_Click(sender, e);

        #endregion
    }

    private void PictureBox1_Click(object sender, EventArgs e)
    {
        #region Apply operation changes

        OpenFileDialog1.CheckFileExists = true;
        OpenFileDialog1.Multiselect = false;
        OpenFileDialog1.Filter = "Images|*.jpg;*.jpeg;*.png|All files|*.*";

        #endregion

        #region Validate input

        if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
            return;

        #endregion

        #region Apply operation changes

        txtPhoto.Text = OpenFileDialog1.FileName;

        PictureBox1.ImageLocation = OpenFileDialog1.FileName;
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

        #endregion
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void btn_last_Click(object sender, EventArgs e) => navigate_records(ids.Length - 1);

    private void btn_prev_Click(object sender, EventArgs e) => navigate_records(inc - 1);

    private void btn_next_Click(object sender, EventArgs e) => navigate_records(inc + 1);

    private void btn_first_Click(object sender, EventArgs e) => navigate_records(0);

    private void dtg_ABorrowLists_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtg ABorrow Lists Cell Click

        if (dtg_ABorrowLists.CurrentRow != null && !dtg_ABorrowLists.CurrentRow.IsNewRow)
            txt_bid.Text = Convert.ToString(dtg_ABorrowLists.CurrentRow.Cells[0].Value);

        #endregion
    }
}
