namespace ERP.domain.entities;

public class ProductionBatch
{
    public int ProductionBatchId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public decimal QuantityProduced { get; set; }
    public decimal ProductionCost { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime ProducedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public DateTime? ArchivedAt { get; set; }

    public Product Product { get; set; } = null!;
}