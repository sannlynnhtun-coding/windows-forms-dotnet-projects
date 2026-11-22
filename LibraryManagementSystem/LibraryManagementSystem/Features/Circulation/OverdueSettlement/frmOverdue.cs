using Shared;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.Circulation.OverdueSettlement;

namespace LibraryManagementSystem;

public partial class frmOverdue : Form
{
    private readonly OverdueSettlementGetOverdueLoansService getLoans;

    private readonly OverdueSettlementGetLoanOverdueDurationService getDuration;

    private readonly OverdueSettlementCalculateOverdueFeeService calculate;

    private readonly OverdueSettlementSettleOverdueLoanService settle;

    private string selectedLoan;

    private bool binding = true;

    public frmOverdue() : this(AppServices.Provider)
    {
    }

    public frmOverdue(IServiceProvider services)
    {
        #region Initialize frm Overdue

        getLoans = services.GetRequiredService<OverdueSettlementGetOverdueLoansService>();

        getDuration = services.GetRequiredService<OverdueSettlementGetLoanOverdueDurationService>();

        calculate = services.GetRequiredService<OverdueSettlementCalculateOverdueFeeService>();

        settle = services.GetRequiredService<OverdueSettlementSettleOverdueLoanService>();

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
            GroupBox7.ClearInputFields();

            GroupBox10.ClearInputFields();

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
        #region Prepare result

        var result = getLoans.GetOverdueLoans(new(txtSearchPborrower.Text));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Bind

        dtgPenalties.BindTable(result.Data.Table);

        dtgPenalties.HideColumns(5, 6);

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
