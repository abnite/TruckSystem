using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

/// <summary>
/// Represents an application or major functional area registered in CentralLogin.
/// </summary>
public class Module : BaseEntity
{
    public int ModuleId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public ICollection<ModuleComponent> ModuleComponents { get; set; } = new List<ModuleComponent>();
    public ICollection<ModuleComponentPermission> ModuleComponentPermissions { get; set; } = new List<ModuleComponentPermission>();
}
