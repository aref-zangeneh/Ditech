namespace Presentation.Areas.Admin.Models.Wallets;

public class WalletHistoryModel
{
    public decimal Amount { get; set; }
    public decimal Balance { get; set; }
    public int CustomerId { get; set; }
    public int? PaymentTransactionId { get; set; }
    public int? OrderId { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public string Description { get; set; }
    public string AdminComment { get; set; }
}
