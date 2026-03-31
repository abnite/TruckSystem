using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class TruckRegister : BaseEntity
{
    public int TruckRegisterId { get; set; }
    public string TruckNo { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public string? AxleType { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? Colour { get; set; }

    public Country? Country { get; set; }
    public ICollection<TruckEntry> TruckEntries { get; set; } = new List<TruckEntry>();
}
