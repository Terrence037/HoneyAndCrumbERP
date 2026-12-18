namespace ERP.domain.entities;

public class CompanyAddOn
{
    public int CompanyAddOnId { get; set; }
    public int CompanyId { get; set; }
    public string ModuleName { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public Company Company { get; set; } = null!;
}