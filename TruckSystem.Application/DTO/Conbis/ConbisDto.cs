namespace TruckSystem.Application.DTO.Conbis;

public class ConbisInvoiceDto
{
    public uint InvoiceId { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? CustomerName { get; set; }
    public decimal? TotalAmount { get; set; }
    public uint? PaymentStatus { get; set; }
    public string? DeliveryOrderNumber { get; set; }
    public string? BLNo { get; set; }
    public string? DeliveryTerminal { get; set; }
    public string? ScheduleDate { get; set; }
    public List<ConbisContainerInfoDto> Containers { get; set; } = new();
}

public class ConbisContainerInfoDto
{
    public string? ContainerNumber { get; set; }
    public string? Size { get; set; }
    public string? Type { get; set; }
    public int? IsScheduled { get; set; }
    public string? ScheduledDate { get; set; }
    public string? TerminalLocation { get; set; }
}
