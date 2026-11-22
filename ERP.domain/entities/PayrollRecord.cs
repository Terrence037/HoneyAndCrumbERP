namespace ERP.domain.entities;

public class PayrollRecord
{
    public int PayrollRecordId { get; set; }
    public int EmployeeId { get; set; }
    public string PayPeriod { get; set; } = string.Empty;
    public decimal GrossPay { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetPay { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Paid
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Employee Employee { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime? ArchivedAt { get; set; }
}