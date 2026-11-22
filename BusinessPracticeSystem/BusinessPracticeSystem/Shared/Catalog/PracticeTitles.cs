namespace BusinessPracticeSystem.Shared.Catalog;

public static class PracticeTitles
{
    #region Exact supplied business title identities

    public static IReadOnlyList<PracticeTitle> All
    {
        get;
    } = Array.AsReadOnly(
        new PracticeTitle[]
    {
        new(1, "Supermarket Billing & POS System"),
        new(2, "Pharmacy & Medical Store Management"),
        new(3, "Restaurant Point of Sale (POS)"),
        new(4, "Cafe Billing Dashboard"),
        new(5, "Bakery Shop Management System"),
        new(6, "Electronics Store Inventory Tracker"),
        new(7, "Warehouse Stock Control System"),
        new(8, "Wholesale Distribution Management"),
        new(9, "Garment & Apparel Shop POS"),
        new(10, "Hardware Store Billing App"),
        new(11, "Mobile Shop Inventory & IMEI Tracker"),
        new(12, "Bookstore Management System"),
        new(13, "Jewelry Shop Billing & Gold Rate App"),
        new(14, "Stationery Store Inventory System"),
        new(15, "Automobile Spare Parts Management"),
        new(16, "Grocery Store Barcode Scanner App"),
        new(17, "E-Commerce Order Fulfillment Desktop App"),
        new(18, "Vendor & Supplier Procurement System"),
        new(19, "Invoice & Receipt PDF Generator"),
        new(20, "Multi-Branch Retail Sync Tool")
    });

    #endregion
}
