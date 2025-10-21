using Microsoft.AspNetCore.Mvc;
using ClientReqApi.Application.DTOs;
using ClientReqApi.Application.Services;

namespace ClientReqApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestsController(IRequestService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RequestDto>>> GetAll(CancellationToken ct = default)
        => Ok(await service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RequestDto>> GetById(int id, CancellationToken ct)
        => (await service.GetByIdAsync(id, ct)) is { } dto ? Ok(dto) : NotFound();

    [HttpPost]
    public async Task<ActionResult<RequestDto>> Create([FromBody] CreateRequestDto dto, CancellationToken ct)
    {
        var createReq = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = createReq.Id }, createReq);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRequestDto dto, CancellationToken ct)
        => await service.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
    
}