using TruckSystem.Application.DTO.Interchanges;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IInterchangeService
{
    Task<PagedResult<InterchangeDto>> GetInterchangesAsync(InterchangeListRequest request, CancellationToken ct = default);
    Task<InterchangeDto?> GetInterchangeByIdAsync(int id, CancellationToken ct = default);
    Task<InterchangeDto?> GetInterchangeByEntryIdAsync(int truckEntryId, CancellationToken ct = default);
    Task<InterchangeDto> CreateInterchangeAsync(CreateInterchangeRequest request, CancellationToken ct = default);
    Task DeleteInterchangeAsync(int id, string deleteReason, CancellationToken ct = default);
    Task<string> GenerateInterchangeNumberAsync(int truckEntryId, CancellationToken ct = default);

    Task<PagedResult<TransferNoteDto>> GetTransferNotesAsync(InterchangeListRequest request, CancellationToken ct = default);
    Task<TransferNoteDto?> GetTransferNoteByIdAsync(int id, CancellationToken ct = default);
    Task<TransferNoteDto> CreateTransferNoteAsync(CreateTransferNoteRequest request, CancellationToken ct = default);
    Task<string> GenerateTransferNoteNumberAsync(int truckEntryId, CancellationToken ct = default);
}
