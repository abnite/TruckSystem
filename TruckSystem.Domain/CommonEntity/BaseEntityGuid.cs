namespace TruckSystem.Domain.CommonEntity;

public abstract class BaseEntityGuid : BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Token { get; set; }
}

// Legacy compatibility aliases - TMS entities historically used AddedBy/DateAdded
// These are aliased to CreatedBy/DateCreated for backwards query compatibility
