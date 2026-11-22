using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem;

public partial class Ledger : Form
{
    private readonly IServiceProvider services;

    public Ledger() : this(AppServices.Provider)
    {
    }

    public Ledger(IServiceProvider services)
    {
        #region Initialize Ledger

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private DataTable plotChoices = new();

    private void cmbPlotNo_Leave(object sender, EventArgs e)
    {
        #region cmb Plot No Leave

        cmbSurveyNo.Items.Clear();

        foreach (string value in plotChoices
            .AsEnumerable()
            .Where(row => Convert.ToString(row["PLOTNO"]) == cmbPlotNo.Text)
            .Select(row => Convert.ToString(row["SURVEYNO"]))
            .Distinct())
            cmbSurveyNo.Items.Add(value);

        #endregion
    }

    private void cmbSurveyNo_Leave(object sender, EventArgs e)
    {
        #region cmb Survey No Leave

        cmbPlotSellId.Items.Clear();

        foreach (DataRow row in plotChoices.Rows)
            if (Convert.ToString(row["PLOTNO"]) == cmbPlotNo.Text
                && Convert.ToString(row["SURVEYNO"]) == cmbSurveyNo.Text)
                cmbPlotSellId.Items.Add(Convert.ToString(row["PLOTSELLID"]));

        if (cmbPlotSellId.Items.Count == 1)
            cmbPlotSellId.SelectedIndex = 0;

        #endregion
    }

    public void reset() => LoadCustomers();

    private void btn_new_Click(object sender, EventArgs e) => reset();

    private void button1_Click(object sender, EventArgs e)
    {
    }

    private void btn_close_Click(object sender, EventArgs e)
    {
        #region btn close Click

        Close();

        #endregion
    }
}
