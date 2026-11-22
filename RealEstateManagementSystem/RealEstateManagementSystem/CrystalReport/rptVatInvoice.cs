namespace RealEstateManagementSystem.CrystalReport
{
    public class rptVatInvoice : DesktopMigration.Reporting.ReportDocument
    {
        public rptVatInvoice()
        {
            #region Initialize rpt Vat Invoice

            Load(System.IO.Path.Combine(System.AppContext.BaseDirectory, @"CrystalReport\rptVatInvoice.rpt"));

            #endregion
        }
    }
}
