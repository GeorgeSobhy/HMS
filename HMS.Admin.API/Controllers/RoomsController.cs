using Microsoft.AspNetCore.Mvc;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Requests.UpdateRequests;
using HMS.Services.Services;

namespace HMS.Admin.API.Controllers;

public class RoomsController : MyCustomControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet("Lookups")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _roomService.AdminGetAll());
    }
    [HttpGet("{id}/booking")]
    public async Task<IActionResult> GetBookingOnADay(Guid id, [FromQuery] DateOnly beginningDate)
    {
        return Ok(await _roomService.GetAllOnADay(id, beginningDate));
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int pageNumber, [FromQuery] int pageSize)
    {
        if (pageNumber < 1 || pageSize < 1) return BadRequest("Page number and page size must be positive integers.");
        if (pageSize > 20) return BadRequest("Page size cannot exceed 20.");
        return Ok(await _roomService.AdminPaginatedListAsync(pageNumber, pageSize));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoomRequest request)
    {
        var response = await _roomService.AdminCreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var response = await _roomService.AdminGetByIdAsync(id);
        return response == null ? NotFound() : Ok(response);
    }

    [HttpPost("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoomRequest request)
    {
        var response = await _roomService.AdminUpdateAsync(id, request);
        return response == null ? NotFound() : Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var response = await _roomService.AdminDeleteAsync(id);
        return response == null ? NotFound() : Ok(response);
    }
}
