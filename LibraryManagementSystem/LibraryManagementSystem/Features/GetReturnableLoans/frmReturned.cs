using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.GetReturnableLoans;
using LibraryManagementSystem.Features.GetReturnedBooks;
using LibraryManagementSystem.Features.GetLoanDetails;
using LibraryManagementSystem.Features.ReturnBook;

namespace LibraryManagementSystem;

public partial class frmReturned : Form
{
    private readonly GetReturnableLoansService getLoans;

    private readonly GetReturnedBooksService getReturned;

    private readonly GetLoanDetailsService getLoan;

    private readonly ReturnBookService returnBook;

    private string selectedLoan;

    private bool binding = true;

    public frmReturned() : this(AppServices.Provider)
    {
    }

    public frmReturned(IServiceProvider services)
    {
        #region Initialize frm Returned

        getLoans = services.GetRequiredService<GetReturnableLoansService>();

        getReturned = services.GetRequiredService<GetReturnedBooksService>();

        getLoan = services.GetRequiredService<GetLoanDetailsService>();

        returnBook = services.GetRequiredService<ReturnBookService>();

        InitializeComponent();

        binding = false;

        #endregion
    }

    private void frmReturned_Load(object sender, EventArgs e) => btnNew_Click(sender, e);

    private void btnNew_Click(object sender, EventArgs e)
    {
        #region btn New Click

        selectedLoan = null;

        FormUi.Clear(grp_Rgroup);

        RefreshLoans();

        txtrbooksSearch_TextChanged(sender, e);

        #endregion
    }

    private void RefreshLoans()
    {
        #region Prepare operation data

        var result = getLoans.Execute(new(txtSearchPborrower.Text));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Apply operation changes

        FormUi.Bind(dtg_RlistReturn, result.Data.Table);

        FormUi.Hide(dtg_RlistReturn, 5, 6);

        #endregion
    }

    private void txtSearchPborrower_TextChanged(object sender, EventArgs e)
    {
        #region txt Search Pborrower Text Changed

        if (!binding)
            RefreshLoans();

        #endregion
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();
}
