using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetPlotReceipts;

namespace RealEstateManagementSystem;

public partial class RECEIPTDETAIL : Form
{
    private readonly IServiceProvider services;

    public RECEIPTDETAIL() : this(AppServices.Provider)
    {
    }

    public RECEIPTDETAIL(IServiceProvider services)
    {
        #region Initialize RECEIPTDETAIL

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public void loadgrid() => LoadRows(false);

    private void btnView_Click(object sender, EventArgs e) => LoadRows(false);

    private void btnSearch_Click(object sender, EventArgs e) => LoadRows(true);

    private void LoadRows(bool dates)
    {
        #region Prepare result

        var result = services.GetRequiredService<GetPlotReceiptsService>().Execute(
            new(
            lblpath.Text,
            dates,
            dtpDateFrom.Value,
            dtpDateTo.Value));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            FormUi.Rows(dgvinstallment, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }

    private void btnExportExcel_Click(object sender, EventArgs e)
    {
    }
}
