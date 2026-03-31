using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class TmsTruckRegister : BaseEntityGuid
{
    public string TruckNo { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public string? AxleType { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? Colour { get; set; }
    public string? CompanyName { get; set; }
    public string? TinNumber { get; set; }

    public Country? Country { get; set; }
    public ICollection<TmsTruckEntry> TruckEntries { get; set; } = new List<TmsTruckEntry>();
}
