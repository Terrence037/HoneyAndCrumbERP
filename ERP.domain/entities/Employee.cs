namespace ERP.domain.entities;

public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal BaseSalary { get; set; }
    public int? BranchId { get; set; }
    public DateTime HireDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public Branch? Branch { get; set; }
    public DateTime? ArchivedAt { get; set; }
}