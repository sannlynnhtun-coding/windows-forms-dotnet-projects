using Shared;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared;
using PayrollSystem.Features.Payroll.PayrollProcessing;

namespace PayrollSystem;

public partial class frm_Payroll : Form
{
    private readonly PayrollProcessingGetPayrollHistoryService history;

    private readonly PayrollProcessingGetNextPayrollNumberService nextNumber;

    private readonly PayrollProcessingGetPayrollEmployeeService employee;

    private readonly PayrollProcessingCalculatePayrollService calculate;

    private readonly PayrollProcessingSavePayrollService save;

    private bool binding = true;

    public frm_Payroll() : this(AppServices.Provider)
    {
    }

    public frm_Payroll(IServiceProvider services)
    {
        #region Initialize frm Payroll

        history = services.GetRequiredService<PayrollProcessingGetPayrollHistoryService>();

        nextNumber = services.GetRequiredService<PayrollProcessingGetNextPayrollNumberService>();

        employee = services.GetRequiredService<PayrollProcessingGetPayrollEmployeeService>();

        calculate = services.GetRequiredService<PayrollProcessingCalculatePayrollService>();

        save = services.GetRequiredService<PayrollProcessingSavePayrollService>();

        InitializeComponent();

        binding = false;

        #endregion
    }

    private void load_data()
    {
        #region load data

        var result = history.GetPayrollHistory(new(txtpsearch.Text));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        dtgParollList.DataSource = result.Data.Table;

        if (dtgParollList.Columns.Count > 0)
            dtgParollList.Columns[0].Visible = false;

        dtgParollList.WrapGrid();

        RefreshPayrollNumber();

        #endregion
    }

    private void Button2_Click(object sender, EventArgs e)
    {
        #region Configure binding

        binding = true;

        #endregion

        #region Execute operation and handle failures

        try
        {
            txtPEmployeeName.Clear();

            txtpremarks.Clear();

            txtPAssignCode.Text = string.Empty;

            GroupBox3.ClearTextFields();

            GroupBox4.ClearTextFields();

            GroupBox5.ClearTextFields();

            GroupBox6.ClearTextFields();

            foreach (var field in new[]
            {
                txtPrateWage,
                txtPregOt,
                txtPholPay,
                txtpgincome,
                txtpnetincome,
                txtpdeducttot,
                txtpcadvance,
                txtpphic,
                txtppagibig,
                txtpdeduct1,
                txtpdeduct2,
                txtpdeduct3,
                txtpdeduct4
            }

            )
                field.Text = "0";
        }
        finally
        {
            binding = false;
        }

        #endregion
    }

    private void frm_Payroll_Load(object sender, EventArgs e) => load_data();

    private void txtpsearch_TextChanged(object sender, EventArgs e) => load_data();
}
