namespace TruckSystem.Application.Options;

public class TruckSystemOptions
{
    public const string SectionName = "TruckSystem";
    public bool EnableAutoConfirmOldTruckArrivals { get; set; } = false;
    public DateTime? CutoffDate { get; set; }
}
