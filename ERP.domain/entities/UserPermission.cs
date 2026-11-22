namespace ERP.domain.entities;

public class UserPermission
{
    public int UserPermissionId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
}