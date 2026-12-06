using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using CrystalDecisions.CrystalReports.Engine;

internal static class OpenReport
{
    internal static void Show(string request, string template, string source)
    {
        #region Read the host application's validated request and display the report

        using (var data = new DataSet())
        using (var report = new ReportDocument())
        using (var window = new ReportViewerForm(Path.GetFileNameWithoutExtension(template)))
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            };

            using (var reader = XmlReader.Create(Path.Combine(request, "data.xml"), settings))
                data.ReadXml(reader, XmlReadMode.ReadSchema);

            report.Load(template);

            if (source == "table")
                report.SetDataSource(data.Tables[0]);
            else
                report.SetDataSource(data);

            window.BindReport(report);

            Application.Run(window);

            window.ClearReport();

            report.Close();
        }

        #endregion
    }
}
