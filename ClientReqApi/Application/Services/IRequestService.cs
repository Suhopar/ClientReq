using ClientReqApi.Application.DTOs;

namespace ClientReqApi.Application.Services;

public interface IRequestService
{
    Task<IReadOnlyList<RequestDto>> GetAllAsync(CancellationToken ct = default);
    Task<RequestDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<RequestDto> CreateAsync(CreateRequestDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateRequestDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
