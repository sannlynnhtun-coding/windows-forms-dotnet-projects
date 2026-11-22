using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Shared.AcademicLookups;

namespace EnrollmentSystem;

public partial class frmSection : Form
{
    private readonly IServiceProvider services;

    public frmSection() : this(AppServices.Provider)
    {
    }

    public frmSection(IServiceProvider services)
    {
        #region Initialize frm Section

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private string id = "";

    private void frmSection_Load(object sender, EventArgs e)
    {
        #region frm Section Load

        id = "";

        txtSection.Clear();

        txtSearch_TextChanged(sender, e);

        LoadLevels();

        #endregion
    }

    private void LoadLevels()
    {
        #region Prepare resultcbo level

        var resultcboLevel = services.GetRequiredService<AcademicLookupsGetLevelsService>().GetLevels(new(""));

        #endregion

        #region Process conditional steps

        if (resultcboLevel.IsSuccess)
        {
            cboLevel.Items.Clear();

            foreach (DataRow row in resultcboLevel.Data.Table.Rows)
                cboLevel.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(resultcboLevel.Message);

        #endregion
    }

    private void dtgList_Click(object sender, EventArgs e)
    {
        #region dtg List Click

        if (dtgList.CurrentRow is null)
            return;

        id = Convert.ToString(dtgList.CurrentRow.Cells[0].Value);

        txtSection.Text = Convert.ToString(dtgList.CurrentRow.Cells[1].Value);

        cboLevel.Text = Convert.ToString(dtgList.CurrentRow.Cells[2].Value);

        #endregion
    }

    private void btnsave_Click(object sender, EventArgs e)
    {
        #region btnsave Click

        if (id == "")
            Create();
        else
            UpdateRecord();

        #endregion
    }
}
