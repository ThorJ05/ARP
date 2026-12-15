using BusinessEsbjerg.Holiday.Domain.Entities;
using BusinessEsbjerg.Holiday.Domain.Enums;
using BusinessEsbjerg.Holiday.Infrastructure.Data;
using BusinessEsbjerg.Holiday.Service.Abstractions;
using LinqToDB;
using LinqToDB.Async;
using LinqToDB.EntityFrameworkCore;

namespace BusinessEsbjerg.Holiday.Infrastructure.Repositories;

// Transfer requests, read and written with linq2db.
public class TransferRequestRepository(AppDbContext context) : ITransferRequestRepository
{
    public async Task<IReadOnlyList<TransferRequest>> GetByStatusAsync(IReadOnlyCollection<RequestStatus> statuses,
        CancellationToken ct = default)
    {
        await using var db = context.CreateLinqToDBConnection();
        return await db.GetTable<TransferRequest>()
            .Where(t => statuses.Contains(t.Status))
            .OrderBy(t => t.CreatedAtUtc)
            .ToListAsync(ct);
    }

    public async Task<TransferRequest?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = context.CreateLinqToDBConnection();
        return await db.GetTable<TransferRequest>().FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<bool> SaveDecisionAsync(TransferRequest transfer, IReadOnlyCollection<LedgerEntry> entries,
        CancellationToken ct = default)
    {
        await using var db = context.CreateLinqToDBConnection();
        await using var transaction = await db.BeginTransactionAsync(ct);

        // only update the transfer if it is still pending, so it can't be decided twice
        var updated = await db.GetTable<TransferRequest>()
            .Where(t => t.Id == transfer.Id && t.Status == RequestStatus.Pending)
            .Set(t => t.Status, transfer.Status)
            .Set(t => t.DecisionReason, transfer.DecisionReason)
            .Set(t => t.DecidedByUserId, transfer.DecidedByUserId)
            .Set(t => t.DecidedAtUtc, transfer.DecidedAtUtc)
            .UpdateAsync(ct);
        if (updated == 0)
        {
            await transaction.RollbackAsync(ct);
            return false;
        }

        foreach (var entry in entries)
            await db.InsertAsync(entry, token: ct);

        await transaction.CommitAsync(ct);
        return true;
    }

    // Newest first, so the latest request is at the top of the list.
    public async Task<IReadOnlyList<TransferRequest>> GetForEmployeeAsync(Guid employeeId, CancellationToken ct = default)
    {
        await using var db = context.CreateLinqToDBConnection();
        return await db.GetTable<TransferRequest>()
            .Where(t => t.EmployeeId == employeeId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .ToListAsync(ct);
    }

    public async Task AddAsync(TransferRequest request, CancellationToken ct = default)
    {
        await using var db = context.CreateLinqToDBConnection();
        await db.InsertAsync(request, token: ct);
    }
}
