using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem;

public partial class PLOTSELL : Form
{
    private readonly IServiceProvider services;

    public PLOTSELL() : this(AppServices.Provider)
    {
    }

    public PLOTSELL(IServiceProvider services)
    {
        #region Initialize PLOTSELL

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private sealed record ScheduleLine(int Number, DateTime Date, int Amount);

    private readonly List<ScheduleLine> schedule = new();

    private int lastSaved;

    public void Reset()
    {
        #region Apply operation changes

        FormUi.Clear(this);

        schedule.Clear();

        dgvinstallment.Rows.Clear();

        txtinstallmentno.Text = "1";

        txttotalinstallmentamount.Text = "0";

        txtbookingamout.Text = "0";

        txtagreementamount.Text = "0";

        LoadCustomers();

        LoadNumber();

        btn_save.Enabled = true;

        btn_update.Enabled = false;

        btn_delete.Enabled = false;

        #endregion
    }

    private void txtrate_TextChanged(object sender, EventArgs e) => Calculate();

    private void txtagreementamount_TextChanged(object sender, EventArgs e) => Calculate();

    private void txtbookingamout_TextChanged(object sender, EventArgs e) => Calculate();

    private void btn_new_Click(object sender, EventArgs e) => Reset();

    private void ShowCustomer()
    {
        #region Prepare operation data

        var screen = services.GetRequiredService<CUSTOMER>();

        #endregion

        #region Apply operation changes

        screen.lblpath.Text = lblpath.Text;

        screen.Show(this);

        screen.Reset();

        #endregion
    }

    private void button1_Click(object sender, EventArgs e) => ShowCustomer();

    private void cmbCustomer_KeyUp(object sender, KeyEventArgs e)
    {
        #region cmb Customer Key Up

        if (e.KeyCode == Keys.F3)
            ShowCustomer();

        #endregion
    }

    private void btn_close_Click(object sender, EventArgs e)
    {
        #region btn close Click

        Close();

        #endregion
    }

    private void dtpInvoiceDate_Leave(object sender, EventArgs e)
    {
    }

    private void PLOTSELL_Load(object sender, EventArgs e)
    {
    }
}
