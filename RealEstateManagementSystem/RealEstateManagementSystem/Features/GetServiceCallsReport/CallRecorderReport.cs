using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetServiceCallsReport;

namespace RealEstateManagementSystem;

public partial class CallRecorderReport : Form
{
    private readonly IServiceProvider services;

    public CallRecorderReport() : this(AppServices.Provider)
    {
    }

    public CallRecorderReport(IServiceProvider services)
    {
        #region Initialize Call Recorder Report

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public void loadgrid()
    {
        #region Prepare result

        var result = services.GetRequiredService<GetServiceCallsReportService>().Execute(new(lblpath.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            FormUi.Rows(dgvinstallment, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }

    private void btnView_Click(object sender, EventArgs e) => loadgrid();

    private void CallRecorderReport_Load(object sender, EventArgs e)
    {
    }
}
