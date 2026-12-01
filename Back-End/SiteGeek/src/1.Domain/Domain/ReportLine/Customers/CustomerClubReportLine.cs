namespace Domain.ReportLine.Customers;

/// <summary>
/// Represents a best customer report line
/// </summary>
public partial class CustomerClubReportLine
{
    public string CategoryName { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
    public decimal TotalValue { get; set; }
    public int ItemsCount { get; set; }
    public decimal TotalDiscountValue { get; set; }
    public string CustomerAgeRange { get; set; } = string.Empty;
    public string TimePeriod { get; set; } = string.Empty;

    #region Nested Classes
    public partial record CustomerClubExcelReportLine
    {
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalValue { get; set; }
        public int OrdersCount { get; set; }
        public string CustomerLevel { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CreatedOn { get; set; } = string.Empty;
        public string OrdersTotalAmount { get; set; } = string.Empty;
        public int ItemsCount { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int RecievedPoints { get; set; }
        public string OrderDescription { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CustomerAgeRange { get; set; } = string.Empty;
        public string CustomerAge { get; set; } = string.Empty;
        public string TimePeriod { get; set; } = string.Empty;

    }
    #endregion
}