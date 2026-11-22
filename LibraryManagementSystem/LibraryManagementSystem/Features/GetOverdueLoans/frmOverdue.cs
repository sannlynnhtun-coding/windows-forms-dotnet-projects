using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.GetOverdueLoans;
using LibraryManagementSystem.Features.GetLoanOverdueDuration;
using LibraryManagementSystem.Features.CalculateOverdueFee;
using LibraryManagementSystem.Features.SettleOverdueLoan;

namespace LibraryManagementSystem;

public partial class frmOverdue : Form
{
    private readonly GetOverdueLoansService getLoans;

    private readonly GetLoanOverdueDurationService getDuration;

    private readonly CalculateOverdueFeeService calculate;

    private readonly SettleOverdueLoanService settle;

    private string selectedLoan;

    private bool binding = true;

    public frmOverdue() : this(AppServices.Provider)
    {
    }

    public frmOverdue(IServiceProvider services)
    {
        #region Initialize frm Overdue

        getLoans = services.GetRequiredService<GetOverdueLoansService>();

        getDuration = services.GetRequiredService<GetLoanOverdueDurationService>();

        calculate = services.GetRequiredService<CalculateOverdueFeeService>();

        settle = services.GetRequiredService<SettleOverdueLoanService>();

        InitializeComponent();

        binding = false;

        #endregion
    }

    private void frmOverdue_Load(object sender, EventArgs e) => btnPenNew_Click(sender, e);

    private void btnPenNew_Click(object sender, EventArgs e)
    {
        #region btn Pen New Click

        binding = true;

        try
        {
            FormUi.Clear(GroupBox7);

            FormUi.Clear(GroupBox10);

            selectedLoan = null;
        }
        finally
        {
            binding = false;
        }

        RefreshLoans();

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

        FormUi.Bind(dtgPenalties, result.Data.Table);

        FormUi.Hide(dtgPenalties, 5, 6);

        #endregion
    }

    private void txtSearchPborrower_TextChanged(object sender, EventArgs e)
    {
        #region txt Search Pborrower Text Changed

        if (!binding)
            RefreshLoans();

        #endregion
    }

    private void btnPenClose_Click(object sender, EventArgs e) => Close();
}
