using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TruckSystem.Infrastructure.Persistence.Conbis;

[Table("TmsInvoices")]
public class TmsInvoice
{
    [Key]
    [Column("InvoiceId")]
    public uint InvoiceId { get; set; }

    [Column("InvoiceNumber")]
    public string? InvoiceNumber { get; set; }

    [Column("DeliveryOrderId")]
    public uint? DeliveryOrderId { get; set; }

    [Column("TotalAmount")]
    public decimal? TotalAmount { get; set; }

    [Column("PaymentStatus")]
    public uint? PaymentStatus { get; set; }

    [Column("InvoiceDate")]
    public DateTime? InvoiceDate { get; set; }
}

[Table("TmsInvoicePayments")]
public class TmsInvoicePayment
{
    [Key]
    [Column("PaymentId")]
    public uint PaymentId { get; set; }

    [Column("InvoiceId")]
    public uint? InvoiceId { get; set; }

    [Column("AmountPaid")]
    public decimal? AmountPaid { get; set; }

    [Column("PaymentDate")]
    public DateTime? PaymentDate { get; set; }

    [Column("PaymentReference")]
    public string? PaymentReference { get; set; }
}

[Table("TmsDeliveryOrders")]
public class TmsDeliveryOrder
{
    [Key]
    [Column("DeliveryOrderId")]
    public uint DeliveryOrderId { get; set; }

    [Column("DeliveryOrderNumber")]
    public string? DeliveryOrderNumber { get; set; }

    [Column("ClearingAgentId")]
    public uint? ClearingAgentId { get; set; }

    [Column("BlNumber")]
    public string? BlNumber { get; set; }

    [Column("CreatedDate")]
    public DateTime? CreatedDate { get; set; }
}

[Table("TmsClearingAgents")]
public class TmsClearingAgent
{
    [Key]
    [Column("ClearingAgentId")]
    public uint ClearingAgentId { get; set; }

    [Column("ClearingAgentName")]
    public string? ClearingAgentName { get; set; }

    [Column("ClearingAgentCode")]
    public string? ClearingAgentCode { get; set; }

    [Column("ContactPhone")]
    public string? ContactPhone { get; set; }

    [Column("ContactEmail")]
    public string? ContactEmail { get; set; }
}

[Table("TFrtdlv")]
public class TFrtdlv
{
    [Key]
    [Column("DlvOrderNo")]
    public string DlvOrderNo { get; set; } = string.Empty;

    [Column("DlvGdsLocCode")]
    public string? DlvGdsLocCode { get; set; }

    [Column("DlvCstmr")]
    public string? DlvCstmr { get; set; }

    [Column("DlvStatus")]
    public string? DlvStatus { get; set; }
}

[Table("TmsContainerSchedule")]
public class TmsContainerSchedule
{
    [Key]
    [Column("ScheduleId")]
    public uint ScheduleId { get; set; }

    [Column("InvoiceId")]
    public uint? InvoiceId { get; set; }

    [Column("InvoiceNumber")]
    public string? InvoiceNumber { get; set; }

    [Column("ContainerNumber")]
    public string? ContainerNumber { get; set; }

    [Column("ContainerSize")]
    public string? ContainerSize { get; set; }

    [Column("ContainerType")]
    public string? ContainerType { get; set; }

    [Column("ScheduleStatus")]
    public int? ScheduleStatus { get; set; }

    [Column("ScheduleDate")]
    public string? ScheduleDate { get; set; }

    [Column("TerminalLocation")]
    public string? TerminalLocation { get; set; }
}
