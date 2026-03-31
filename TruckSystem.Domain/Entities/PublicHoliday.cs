using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class PublicHoliday : BaseEntity
{
    public int PublicHolidayId { get; set; }
    public DateTime HolidayDate { get; set; }
    public string? Description { get; set; }
}
