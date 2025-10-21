using ClientReqApi.Domain;

namespace ClientReqApi.Infrastructure.Repositories;

public interface IRequestRepository
{
    Task<IReadOnlyList<Request>> GetAllAsync(CancellationToken ct = default);
    Task<Request?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Request> AddAsync(Request request, CancellationToken ct = default);
    Task UpdateAsync(Request request, CancellationToken ct = default);
    Task DeleteAsync(Request request, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
}