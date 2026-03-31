using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class Unit : BaseEntity
{
    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public int UnitFreeDays { get; set; }
    public string? Token { get; set; }
    public string? EntryType { get; set; }

    public ICollection<TruckEntry> TruckEntries { get; set; } = new List<TruckEntry>();
}
