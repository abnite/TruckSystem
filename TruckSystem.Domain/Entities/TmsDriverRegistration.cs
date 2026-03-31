using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class TmsDriverRegistration : BaseEntityGuid
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string LicenseNo { get; set; } = string.Empty;
    public DateTime LicenseExpireDate { get; set; }
    public int CountryId { get; set; }

    public Country? Country { get; set; }
    public ICollection<TmsTruckEntry> TruckEntries { get; set; } = new List<TmsTruckEntry>();
}
