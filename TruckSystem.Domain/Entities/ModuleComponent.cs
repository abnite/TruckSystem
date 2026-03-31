using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

/// <summary>
/// Associates components to a module, defining the module's functional screens/areas.
/// </summary>
public class ModuleComponent : BaseEntity
{
    public int ModuleComponentId { get; set; }
    public int ModuleId { get; set; }
    public int ComponentId { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public Module? Module { get; set; }
    public Component? Component { get; set; }
    public ICollection<ModuleComponentPermission> ModuleComponentPermissions { get; set; } = new List<ModuleComponentPermission>();
}
