using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class Country : BaseEntity
{
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;

    public ICollection<Driver> Drivers { get; set; } = new List<Driver>();
    public ICollection<TruckRegister> TruckRegisters { get; set; } = new List<TruckRegister>();
}
