using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

/// <summary>
/// Represents an action a user can perform (e.g. View, Create, Edit, Delete, Approve).
/// </summary>
public class Permission : BaseEntity
{
    public int PermissionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ComponentPermission> ComponentPermissions { get; set; } = new List<ComponentPermission>();
    public ICollection<ModuleComponentPermission> ModuleComponentPermissions { get; set; } = new List<ModuleComponentPermission>();
}
