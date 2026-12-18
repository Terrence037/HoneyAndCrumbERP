namespace ERP.domain.entities;

public class Product
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ItemType { get; set; } = "Menu"; // Menu, Ingredient
    public string Unit { get; set; } = "pcs";      // pcs, kg, g, L, box
    public int? CategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ArchivedAt { get; set; }

    public Category? Category { get; set; }
}