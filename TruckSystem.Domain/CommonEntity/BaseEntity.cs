namespace TruckSystem.Domain.CommonEntity;

public abstract class BaseEntity
{
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DateDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public string? DeleteReason { get; set; }
}
