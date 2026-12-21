using Microsoft.AspNetCore.Mvc;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Requests.UpdateRequests;
using HMS.Services.Services;

namespace HMS.API.Controllers;

public class RoomsController : MyCustomControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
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
        return Ok(await _roomService.PaginatedListAsync(pageNumber, pageSize));
    }

    


}
