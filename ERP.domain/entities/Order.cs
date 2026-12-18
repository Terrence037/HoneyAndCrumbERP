namespace ERP.domain.entities;

public class Order
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public decimal VatableSales { get; set; }
    public decimal VatAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public string OrderStatus { get; set; } = "Pending"; // Pending, Baking, Ready, Completed, Cancelled
    public string PaymentStatus { get; set; } = "Unpaid"; // Unpaid, Partial, Paid

    public Customer Customer { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public int? BranchId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? ArchivedAt { get; set; }
    public Branch? Branch { get; set; }
}