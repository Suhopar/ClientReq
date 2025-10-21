
using AutoMapper;
using ClientReqApi.Application.DTOs;
using ClientReqApi.Domain;
using ClientReqApi.Infrastructure.Repositories;

namespace ClientReqApi.Application.Services;

public class RequestService(IRequestRepository repo, IMapper mapper) : IRequestService
{
    public async Task<IReadOnlyList<RequestDto>> GetAllAsync(CancellationToken ct = default)
        => mapper.Map<IReadOnlyList<RequestDto>>(
            await repo.GetAllAsync(ct)
            );

    public async Task<RequestDto?> GetByIdAsync(int id, CancellationToken ct = default)
        => (await repo.GetByIdAsync(id, ct)) is { } e ? mapper.Map<RequestDto>(e) : null;

    public async Task<RequestDto> CreateAsync(CreateRequestDto dto, CancellationToken ct = default)
    {
        var request = mapper.Map<Request>(dto);
        request.CreatedAt = request.UpdatedAt = DateTime.UtcNow;
        await repo.AddAsync(request, ct);
        return mapper.Map<RequestDto>(request);
    }

    public async Task<bool> UpdateAsync(int id, UpdateRequestDto dto, CancellationToken ct = default)
    {
        var request = await repo.GetByIdAsync(id, ct);
        if (request is null)
            return false;

        request.Title = dto.Title;
        request.Description = dto.Description;
        request.Priority = Enum.Parse<Priority>(dto.Priority, ignoreCase: true);
        request.Category = dto.Category;
        request.UpdatedAt = DateTime.UtcNow;

        await repo.UpdateAsync(request, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var request = await repo.GetByIdAsync(id, ct);
        if (request is null)
            return false;

        await repo.DeleteAsync(request, ct);
        return true;
    }

}