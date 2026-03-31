using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class ByPassDays : BaseEntity
{
    public int ByPassDaysId { get; set; }
    public int NumberOfDays { get; set; }
    public bool IsActive { get; set; } = true;
}
