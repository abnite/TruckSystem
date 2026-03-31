using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Payments;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class PaymentsController : ApiBaseController
{
    public PaymentsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet("by-entry/{truckEntryId:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetByTruckEntry(int truckEntryId, CancellationToken ct)
        => OkResponse(await UnitOfWork.Payments.GetPaymentsForTruckEntryAsync(truckEntryId, ct));

    [HttpPost]
    [Authorize(Policy = "CanManageTrucks")]
    public async Task<IActionResult> Create([FromBody] CreatePaymentRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Payments.CreatePaymentAsync(request, ct), "Payment recorded.");
}
