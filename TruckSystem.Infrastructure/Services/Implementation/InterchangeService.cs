using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Interchanges;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Entities;
using TruckSystem.Infrastructure.Helpers;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class InterchangeService : IInterchangeService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly InterchangeNumberGenerator _numberGenerator;

    public InterchangeService(IApplicationDbContext context, ICurrentUserService currentUser, InterchangeNumberGenerator numberGenerator)
    {
        _context = context;
        _currentUser = currentUser;
        _numberGenerator = numberGenerator;
    }

    public async Task<PagedResult<InterchangeDto>> GetInterchangesAsync(InterchangeListRequest request, CancellationToken ct = default)
    {
        var query = _context.Interchanges
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.TruckNo))
            query = query.Where(x => x.TruckEntry != null && x.TruckEntry.TruckRegister != null
                && x.TruckEntry.TruckRegister.TruckNo.Contains(request.TruckNo));
        if (!string.IsNullOrWhiteSpace(request.InterchangeNo))
            query = query.Where(x => x.InterchangeNo.Contains(request.InterchangeNo));
        if (!string.IsNullOrWhiteSpace(request.Destination))
            query = query.Where(x => x.Destination.Contains(request.Destination));
        if (request.DateFrom.HasValue)
            query = query.Where(x => x.FinalDate >= request.DateFrom.Value);
        if (request.DateTo.HasValue)
            query = query.Where(x => x.FinalDate <= request.DateTo.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.DateAdded)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new InterchangeDto(
                x.InterchangeId, x.InterchangeNo, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.FinalDate, x.BLNo, x.DONo, x.DriverNo, x.Destination,
                x.GoodDescription, x.TruckBackNo, x.Agency, x.AgentName, x.AgentPhoneNo,
                x.SealNumber, x.ShippingLineReferenceNo, x.DateAdded, x.AddedBy))
            .ToListAsync(ct);

        return new PagedResult<InterchangeDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<InterchangeDto?> GetInterchangeByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Interchanges.Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Where(x => x.InterchangeId == id && !x.IsDeleted)
            .Select(x => new InterchangeDto(x.InterchangeId, x.InterchangeNo, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.FinalDate, x.BLNo, x.DONo, x.DriverNo, x.Destination, x.GoodDescription,
                x.TruckBackNo, x.Agency, x.AgentName, x.AgentPhoneNo, x.SealNumber,
                x.ShippingLineReferenceNo, x.DateAdded, x.AddedBy))
            .FirstOrDefaultAsync(ct);

    public async Task<InterchangeDto?> GetInterchangeByEntryIdAsync(int truckEntryId, CancellationToken ct = default) =>
        await _context.Interchanges.Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Where(x => x.TruckEntryId == truckEntryId && !x.IsDeleted)
            .Select(x => new InterchangeDto(x.InterchangeId, x.InterchangeNo, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.FinalDate, x.BLNo, x.DONo, x.DriverNo, x.Destination, x.GoodDescription,
                x.TruckBackNo, x.Agency, x.AgentName, x.AgentPhoneNo, x.SealNumber,
                x.ShippingLineReferenceNo, x.DateAdded, x.AddedBy))
            .FirstOrDefaultAsync(ct);

    public async Task<InterchangeDto> CreateInterchangeAsync(CreateInterchangeRequest request, CancellationToken ct = default)
    {
        var interchangeNo = await _numberGenerator.GenerateInterchangeNumberAsync(request.TruckEntryId, ct);

        var interchange = new Interchange
        {
            InterchangeNo = interchangeNo,
            TruckEntryId = request.TruckEntryId,
            FinalDate = request.FinalDate,
            BLNo = request.BLNo,
            DONo = request.DONo,
            DriverNo = request.DriverNo,
            Destination = request.Destination,
            GoodDescription = request.GoodDescription,
            TruckBackNo = request.TruckBackNo,
            Agency = request.Agency,
            AgentName = request.AgentName,
            AgentPhoneNo = request.AgentPhoneNo,
            AgentId = request.AgentId,
            SealNumber = request.SealNumber,
            ShippingLineReferenceNo = request.ShippingLineReferenceNo,
            AddedBy = _currentUser.UserName,
            DateAdded = DateTime.UtcNow
        };

        _context.Interchanges.Add(interchange);
        await _context.SaveChangesAsync(ct);
        return (await GetInterchangeByIdAsync(interchange.InterchangeId, ct))!;
    }

    public async Task DeleteInterchangeAsync(int id, string deleteReason, CancellationToken ct = default)
    {
        var interchange = await _context.Interchanges.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Interchange {id} not found.");

        interchange.IsDeleted = true;
        interchange.DateDeleted = DateTime.UtcNow;
        interchange.DeletedBy = _currentUser.UserName;
        interchange.DeleteReason = deleteReason;
        await _context.SaveChangesAsync(ct);
    }

    public Task<string> GenerateInterchangeNumberAsync(int truckEntryId, CancellationToken ct = default) =>
        _numberGenerator.GenerateInterchangeNumberAsync(truckEntryId, ct);

    public async Task<PagedResult<TransferNoteDto>> GetTransferNotesAsync(InterchangeListRequest request, CancellationToken ct = default)
    {
        var query = _context.TransferNotes
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.TruckNo))
            query = query.Where(x => x.TruckEntry != null && x.TruckEntry.TruckRegister != null
                && x.TruckEntry.TruckRegister.TruckNo.Contains(request.TruckNo));
        if (request.DateFrom.HasValue) query = query.Where(x => x.FinalDate >= request.DateFrom.Value);
        if (request.DateTo.HasValue) query = query.Where(x => x.FinalDate <= request.DateTo.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.DateAdded)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new TransferNoteDto(x.TransferNoteId, x.TransferNoteNo, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.FinalDate, x.BLNo, x.DONo, x.DriverNo, x.Destination, x.TruckBackNo,
                x.Agency, x.AgentName, x.ArrivalStatus))
            .ToListAsync(ct);

        return new PagedResult<TransferNoteDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<TransferNoteDto?> GetTransferNoteByIdAsync(int id, CancellationToken ct = default) =>
        await _context.TransferNotes.Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Where(x => x.TransferNoteId == id && !x.IsDeleted)
            .Select(x => new TransferNoteDto(x.TransferNoteId, x.TransferNoteNo, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.FinalDate, x.BLNo, x.DONo, x.DriverNo, x.Destination, x.TruckBackNo,
                x.Agency, x.AgentName, x.ArrivalStatus))
            .FirstOrDefaultAsync(ct);

    public async Task<TransferNoteDto> CreateTransferNoteAsync(CreateTransferNoteRequest request, CancellationToken ct = default)
    {
        var transferNoteNo = await _numberGenerator.GenerateTransferNoteNumberAsync(request.TruckEntryId, ct);

        var transferNote = new TransferNote
        {
            TransferNoteNo = transferNoteNo,
            TruckEntryId = request.TruckEntryId,
            FinalDate = request.FinalDate,
            BLNo = request.BLNo,
            DONo = request.DONo,
            DriverNo = request.DriverNo,
            Destination = request.Destination,
            GoodDescription = request.GoodDescription,
            TruckBackNo = request.TruckBackNo,
            Agency = request.Agency,
            AgentName = request.AgentName,
            AgentPhoneNo = request.AgentPhoneNo,
            AgentId = request.AgentId,
            SealNumber = request.SealNumber,
            ShippingLineReferenceNo = request.ShippingLineReferenceNo,
            AddedBy = _currentUser.UserName,
            DateAdded = DateTime.UtcNow
        };

        _context.TransferNotes.Add(transferNote);
        await _context.SaveChangesAsync(ct);
        return (await GetTransferNoteByIdAsync(transferNote.TransferNoteId, ct))!;
    }

    public Task<string> GenerateTransferNoteNumberAsync(int truckEntryId, CancellationToken ct = default) =>
        _numberGenerator.GenerateTransferNoteNumberAsync(truckEntryId, ct);
}
