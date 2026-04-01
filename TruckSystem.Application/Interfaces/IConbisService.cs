using TruckSystem.Application.DTO.Conbis;

namespace TruckSystem.Application.Interfaces;

public interface IConbisService
{
    /// <summary>
    /// Looks up an invoice from the Conbis MySQL database and returns full invoice
    /// details including containers. Used during appointment booking to validate
    /// the invoice and check container schedules.
    /// </summary>
    Task<ConbisInvoiceDto?> GetInvoiceDetailsAsync(string invoiceNumber, CancellationToken cancellationToken = default);
}
