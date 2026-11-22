namespace RealEstateManagementSystem
{
    public class rptInvoice : DesktopMigration.Reporting.ReportDocument
    {
        public rptInvoice()
        {
            #region Initialize rpt Invoice

            Load(System.IO.Path.Combine(System.AppContext.BaseDirectory, @"rptInvoice.rpt"));

            #endregion
        }
    }
}
