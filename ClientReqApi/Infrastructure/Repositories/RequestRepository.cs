
namespace ClientReqApi.Infrastructure.Repositories;

using ClientReqApi.Domain;
using Microsoft.EntityFrameworkCore;

public class RequestRepository(AppDbContext db) : IRequestRepository
{
    public async Task<IReadOnlyList<Request>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Requests
        .AsNoTracking()
        .OrderBy(x => x.Id)
        .ToListAsync(ct);
    }

    public Task<Request?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Requests.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<Request> AddAsync(Request request, CancellationToken ct = default)
    {
        await db.Requests.AddAsync(request, ct);
        await db.SaveChangesAsync(ct);
        return request;
    }

    public async Task UpdateAsync(Request request, CancellationToken ct = default)
    {
        db.Requests.Update(request);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Request request, CancellationToken ct = default)
    {
        db.Requests.Remove(request);
        await db.SaveChangesAsync(ct);
    }
    
    public Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        db.Requests.AnyAsync(x => x.Id == id, ct);
}