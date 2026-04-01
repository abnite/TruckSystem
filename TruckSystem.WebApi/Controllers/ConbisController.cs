using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.UnitOfWork;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.WebApi.Controllers;

/// <summary>
/// Read-only access to the external Conbis MySQL database.
/// Used primarily during appointment booking to validate invoices
/// and check container schedule status.
/// </summary>
[Authorize]
public class ConbisController : ApiBaseController
{
    private readonly IUnitOfWork _uow;

    public ConbisController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    /// <summary>
    /// Retrieves invoice details from Conbis by invoice number,
    /// including all associated containers and their schedule status.
    /// </summary>
    [HttpGet("invoices/{invoiceNumber}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInvoiceDetails(
        string invoiceNumber,
        CancellationToken cancellationToken)
    {
        var result = await _uow.Conbis.GetInvoiceDetailsAsync(invoiceNumber, cancellationToken);
        if (result is null)
            return NotFoundResponse($"Invoice '{invoiceNumber}' was not found in Conbis.");

        return OkResponse(result);
    }
}
