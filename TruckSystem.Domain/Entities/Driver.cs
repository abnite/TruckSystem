using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class Driver : BaseEntity
{
    public int DriverId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string LicenseNo { get; set; } = string.Empty;
    public DateTime LicenseExpireDate { get; set; }
    public int CountryId { get; set; }

    public Country? Country { get; set; }
    public ICollection<TruckEntry> TruckEntries { get; set; } = new List<TruckEntry>();
}
