namespace ERP.domain.entities;

public class PayrollRecord
{
    public int PayrollRecordId { get; set; }
    public int EmployeeId { get; set; }
    public string PayPeriod { get; set; } = string.Empty;
    public string PaySchedule { get; set; } = "Semi-Monthly"; // Semi-Monthly, Monthly

    // Earnings & Adjustments
    public decimal BasicPay { get; set; }
    public decimal OvertimeHolidayPay { get; set; }
    public decimal TaxableAllowances { get; set; }
    public decimal NonTaxableAllowances { get; set; }
    public decimal AbsencesTardiness { get; set; }
    public decimal GrossPay { get; set; }

    // 2026 PH Government Contributions (Employee Share)
    public decimal SssContribution { get; set; }
    public decimal PhilHealthContribution { get; set; }
    public decimal PagIbigContribution { get; set; }

    // Tax & Other Deductions
    public decimal TaxableIncome { get; set; }
    public decimal WithholdingTax { get; set; }
    public decimal OtherDeductions { get; set; } // Loans / Cash Advances
    public decimal Deductions { get; set; }      // Total Deductions
    public decimal NetPay { get; set; }

    public string Status { get; set; } = "Pending"; // Pending, Paid
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public DateTime? ArchivedAt { get; set; }

    public Employee Employee { get; set; } = null!;
}