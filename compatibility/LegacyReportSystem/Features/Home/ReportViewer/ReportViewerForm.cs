using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;

internal sealed class ReportViewerForm : Form
{
    private readonly CrystalReportViewer _viewer = new CrystalReportViewer();

    internal ReportViewerForm(string title)
    {
        #region Set up the native Crystal report viewer

        Text = title;

        Width = 1100;

        Height = 800;

        StartPosition = FormStartPosition.CenterScreen;

        _viewer.Dock = DockStyle.Fill;

        Controls.Add(_viewer);

        #endregion
    }

    internal void BindReport(ReportDocument report) => _viewer.ReportSource = report;

    internal void ClearReport() => _viewer.ReportSource = null;
}
