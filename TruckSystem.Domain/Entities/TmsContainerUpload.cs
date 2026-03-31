using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class TmsContainerUpload : BaseEntityGuid
{
    public string FileName { get; set; } = string.Empty;
    public string? FilePath { get; set; }
    public int UnitId { get; set; }
    public bool IsProcessed { get; set; } = false;
    public DateTime? ProcessedAt { get; set; }
    public string? ProcessedBy { get; set; }
    public string? ErrorMessage { get; set; }

    public Unit? Unit { get; set; }
}
