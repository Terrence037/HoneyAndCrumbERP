using ERP.domain.entities;
using Microsoft.AspNetCore.Identity;

namespace ERP.infrastructure.data;

public class ApplicationUser : IdentityUser
{
    public int? CompanyId { get; set; }
    public int? EmployeeId { get; set; }
    public int? BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Staff";
    public string OverridePin { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? ArchivedAt { get; set; }

    public Company? Company { get; set; }
    public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
}