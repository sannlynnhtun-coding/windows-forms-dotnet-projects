using Shared;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.Circulation.Returns;

namespace LibraryManagementSystem;

public partial class frmReturned : Form
{
    private readonly ReturnsGetReturnableLoansService getLoans;

    private readonly ReturnsGetReturnedBooksService getReturned;

    private readonly ReturnsGetLoanDetailsService getLoan;

    private readonly ReturnsReturnBookService returnBook;

    private string selectedLoan;

    private bool binding = true;

    public frmReturned() : this(AppServices.Provider)
    {
    }

    public frmReturned(IServiceProvider services)
    {
        #region Initialize frm Returned

        getLoans = services.GetRequiredService<ReturnsGetReturnableLoansService>();

        getReturned = services.GetRequiredService<ReturnsGetReturnedBooksService>();

        getLoan = services.GetRequiredService<ReturnsGetLoanDetailsService>();

        returnBook = services.GetRequiredService<ReturnsReturnBookService>();

        InitializeComponent();

        binding = false;

        #endregion
    }

    private void frmReturned_Load(object sender, EventArgs e) => btnNew_Click(sender, e);

    private void btnNew_Click(object sender, EventArgs e)
    {
        #region btn New Click

        selectedLoan = null;

        grp_Rgroup.ClearInputFields();

        RefreshLoans();

        txtrbooksSearch_TextChanged(sender, e);

        #endregion
    }

    private void RefreshLoans()
    {
        #region Prepare result

        var result = getLoans.GetReturnableLoans(new(txtSearchPborrower.Text));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Bind

        dtg_RlistReturn.BindTable(result.Data.Table);

        dtg_RlistReturn.HideColumns(5, 6);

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
