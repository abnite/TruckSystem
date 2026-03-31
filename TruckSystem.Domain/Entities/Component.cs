using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

/// <summary>
/// Represents a screen, feature, page, menu item, or functional section within a module.
/// </summary>
public class Component : BaseEntity
{
    public int ComponentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Route { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public ICollection<ComponentPermission> ComponentPermissions { get; set; } = new List<ComponentPermission>();
    public ICollection<ModuleComponent> ModuleComponents { get; set; } = new List<ModuleComponent>();
    public ICollection<ModuleComponentPermission> ModuleComponentPermissions { get; set; } = new List<ModuleComponentPermission>();
}
