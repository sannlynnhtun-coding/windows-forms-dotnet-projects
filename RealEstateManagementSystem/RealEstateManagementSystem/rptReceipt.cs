namespace RealEstateManagementSystem
{
    public class rptReceipt : DesktopMigration.Reporting.ReportDocument
    {
        public rptReceipt()
        {
            #region Initialize rpt Receipt

            Load(System.IO.Path.Combine(System.AppContext.BaseDirectory, @"rptReceipt.rpt"));

            #endregion
        }
    }
}
