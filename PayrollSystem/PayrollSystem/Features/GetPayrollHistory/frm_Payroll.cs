using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;
using PayrollSystem.Features.GetPayrollHistory;
using PayrollSystem.Features.GetNextPayrollNumber;
using PayrollSystem.Features.GetPayrollEmployee;
using PayrollSystem.Features.CalculatePayroll;
using PayrollSystem.Features.SavePayroll;

namespace PayrollSystem;

public partial class frm_Payroll : Form
{
    private readonly GetPayrollHistoryService history;

    private readonly GetNextPayrollNumberService nextNumber;

    private readonly GetPayrollEmployeeService employee;

    private readonly CalculatePayrollService calculate;

    private readonly SavePayrollService save;

    private bool binding = true;

    public frm_Payroll() : this(AppServices.Provider)
    {
    }

    public frm_Payroll(IServiceProvider services)
    {
        #region Initialize frm Payroll

        history = services.GetRequiredService<GetPayrollHistoryService>();

        nextNumber = services.GetRequiredService<GetNextPayrollNumberService>();

        employee = services.GetRequiredService<GetPayrollEmployeeService>();

        calculate = services.GetRequiredService<CalculatePayrollService>();

        save = services.GetRequiredService<SavePayrollService>();

        InitializeComponent();

        binding = false;

        #endregion
    }

    private void load_data()
    {
        #region load data

        var result = history.Execute(new(txtpsearch.Text));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        dtgParollList.DataSource = result.Data.Table;

        if (dtgParollList.Columns.Count > 0)
            dtgParollList.Columns[0].Visible = false;

        FormPresentation.WrapGrid(dtgParollList);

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

            FormPresentation.ClearTextFields(GroupBox3);

            FormPresentation.ClearTextFields(GroupBox4);

            FormPresentation.ClearTextFields(GroupBox5);

            FormPresentation.ClearTextFields(GroupBox6);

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
