namespace ERP.domain.entities;

public class StockTransaction
{
    public int StockTransactionId { get; set; }
    public int ProductId { get; set; }
    public string TransactionType { get; set; } = string.Empty; // Opening Stock, Purchase (PO), Production Output, Production Consumed, Order Sale, Order Edit, Cancel Restock, Manual Adjustment
    public string ReferenceNumber { get; set; } = string.Empty;
    public decimal QuantityChange { get; set; }
    public decimal BalanceAfter { get; set; }
    public decimal UnitCost { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
}