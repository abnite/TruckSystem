using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

/// <summary>
/// Final access mapping: Module + Component + Permission = assignable access rule for CentralLogin.
/// This is the unit that CentralLogin assigns to users.
/// </summary>
public class ModuleComponentPermission : BaseEntity
{
    public int ModuleComponentPermissionId { get; set; }
    public int ModuleId { get; set; }
    public int ComponentId { get; set; }
    public int PermissionId { get; set; }
    public bool IsActive { get; set; } = true;

    public Module? Module { get; set; }
    public Component? Component { get; set; }
    public Permission? Permission { get; set; }
}
