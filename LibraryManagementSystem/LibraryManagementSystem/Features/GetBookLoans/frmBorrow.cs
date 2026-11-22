using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.GetBookDetails;
using LibraryManagementSystem.Features.GetBorrowerDetails;
using LibraryManagementSystem.Features.GetBookLoans;
using LibraryManagementSystem.Features.GetBorrowingOptions;
using LibraryManagementSystem.Features.BorrowBook;

namespace LibraryManagementSystem;

public partial class frmBorrow : Form
{
    private readonly GetBookDetailsService getBook;

    private readonly GetBorrowerDetailsService getBorrower;

    private readonly GetBookLoansService getLoans;

    private readonly GetBorrowingOptionsService getOptions;

    private readonly BorrowBookService borrowBook;

    private bool binding = true;

    public frmBorrow() : this(AppServices.Provider)
    {
    }

    public frmBorrow(IServiceProvider services)
    {
        #region Initialize frm Borrow

        getBook = services.GetRequiredService<GetBookDetailsService>();

        getBorrower = services.GetRequiredService<GetBorrowerDetailsService>();

        getLoans = services.GetRequiredService<GetBookLoansService>();

        getOptions = services.GetRequiredService<GetBorrowingOptionsService>();

        borrowBook = services.GetRequiredService<BorrowBookService>();

        InitializeComponent();

        binding = false;

        #endregion
    }

    private void frmBorrow_Load(object sender, EventArgs e) => btnNew_Click(sender, e);

    private void btnNew_Click(object sender, EventArgs e)
    {
        #region btn New Click

        binding = true;

        try
        {
            FormUi.Clear(GroupBox1);

            FormUi.Clear(grp_Bgroup);
        }
        finally
        {
            binding = false;
        }

        RefreshLoans();

        var result = getOptions.Execute(new());

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        SetAutocomplete(txtAccesionNumBorrow, result.Data.Books);

        SetAutocomplete(txtBorrowerId, result.Data.Borrowers);

        #endregion
    }

    private static void SetAutocomplete(TextBox box, DataTable table)
    {
        #region Prepare values

        var values = new AutoCompleteStringCollection();

        #endregion

        #region Process items

        foreach (DataRow row in table.Rows)
            values.Add(Convert.ToString(row[0]));

        #endregion

        #region Configure box

        box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        box.AutoCompleteSource = AutoCompleteSource.CustomSource;
        box.AutoCompleteCustomSource = values;

        #endregion
    }

    private void RefreshLoans()
    {
        #region Prepare result

        var result = getLoans.Execute(new(txt_Search.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            FormUi.Bind(dtg_BlistOfBooks, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }

    private void check_due_Tick(object sender, EventArgs e)
    {
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void txt_Search_TextChanged(object sender, EventArgs e)
    {
        #region txt Search Text Changed

        if (!binding)
            RefreshLoans();

        #endregion
    }
}
