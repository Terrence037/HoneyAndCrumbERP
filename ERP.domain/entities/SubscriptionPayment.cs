namespace ERP.domain.entities;

public class SubscriptionPayment
{
    public int SubscriptionPaymentId { get; set; }
    public int CompanyId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string AddOnModules { get; set; } = string.Empty;
    public decimal BasePlanPrice { get; set; }
    public decimal AddOnsPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = "GCash";
    public string ReferenceNumber { get; set; } = string.Empty;
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;

    public Company Company { get; set; } = null!;
}