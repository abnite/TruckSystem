using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

/// <summary>
/// Maps which permissions are valid/applicable for a given component.
/// </summary>
public class ComponentPermission : BaseEntity
{
    public int ComponentPermissionId { get; set; }
    public int ComponentId { get; set; }
    public int PermissionId { get; set; }
    public bool IsActive { get; set; } = true;

    public Component? Component { get; set; }
    public Permission? Permission { get; set; }
}
