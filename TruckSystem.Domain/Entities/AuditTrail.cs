namespace TruckSystem.Domain.Entities;

public class AuditTrail
{
    public int TrailId { get; set; }
    public string? TrailActivity { get; set; }
    public string? ChangedBy { get; set; }
    public string? KeyValues { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime ChangedDate { get; set; }
    public string? TableName { get; set; }
    public string? IpAddress { get; set; }
    public string? MacAddress { get; set; }
}
