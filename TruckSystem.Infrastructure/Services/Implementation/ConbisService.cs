using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.DTO.Conbis;
using TruckSystem.Application.Interfaces;
using TruckSystem.Infrastructure.Persistence.Conbis;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class ConbisService : IConbisService
{
    private readonly ConbisDbContext _conbis;

    public ConbisService(ConbisDbContext conbis)
    {
        _conbis = conbis;
    }

    public async Task<ConbisInvoiceDto?> GetInvoiceDetailsAsync(
        string invoiceNumber,
        CancellationToken cancellationToken = default)
    {
        var header = await GetInvoiceHeaderAsync(invoiceNumber, cancellationToken);
        if (header is null) return null;

        header.Containers = await GetContainerInfoAsync(header.InvoiceId, cancellationToken);
        return header;
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    private async Task<ConbisInvoiceDto?> GetInvoiceHeaderAsync(
        string invoiceNumber,
        CancellationToken ct)
    {
        var result = await (
            from inv in _conbis.TmsInvoices
            where inv.InvoiceNumber == invoiceNumber
            join pay in _conbis.TmsInvoicePayments
                on inv.InvoiceId equals (uint?)pay.InvoiceId into payments
            from pay in payments.DefaultIfEmpty()
            join deo in _conbis.TmsDeliveryOrders
                on inv.DeliveryOrderId equals deo.DeliveryOrderId into deliveryOrders
            from deo in deliveryOrders.DefaultIfEmpty()
            join ag in _conbis.TmsClearingAgents
                on (uint?)deo.ClearingAgentId equals ag.ClearingAgentId into agents
            from ag in agents.DefaultIfEmpty()
            join mainDo in _conbis.TFrtdlv
                on deo.DeliveryOrderNumber equals mainDo.DlvOrderNo into mainDos
            from mainDo in mainDos.DefaultIfEmpty()
            join invCont in _conbis.TmsContainerSchedule
                on inv.InvoiceNumber equals invCont.InvoiceNumber into invoiceContainers
            from invCont in invoiceContainers.DefaultIfEmpty()
            select new ConbisInvoiceDto
            {
                InvoiceId = inv.InvoiceId,
                InvoiceNumber = inv.InvoiceNumber,
                CustomerName = ag.ClearingAgentName,
                TotalAmount = inv.TotalAmount,
                PaymentStatus = inv.PaymentStatus,
                DeliveryOrderNumber = deo.DeliveryOrderNumber,
                BLNo = deo.BlNumber,
                DeliveryTerminal = mainDo.DlvGdsLocCode,
                ScheduleDate = invCont.ScheduleDate
            }
        ).FirstOrDefaultAsync(ct);

        return result;
    }

    private async Task<List<ConbisContainerInfoDto>> GetContainerInfoAsync(
        uint invoiceId,
        CancellationToken ct)
    {
        return await (
            from invCont in _conbis.TmsContainerSchedule
            where invCont.InvoiceId == invoiceId
            select new ConbisContainerInfoDto
            {
                ContainerNumber = invCont.ContainerNumber,
                Size = invCont.ContainerSize,
                Type = invCont.ContainerType,
                IsScheduled = invCont.ScheduleStatus,
                ScheduledDate = invCont.ScheduleDate,
                TerminalLocation = invCont.TerminalLocation
            }
        ).ToListAsync(ct);
    }
}
