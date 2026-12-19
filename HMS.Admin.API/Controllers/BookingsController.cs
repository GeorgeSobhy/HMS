using Microsoft.AspNetCore.Mvc;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Requests.UpdateRequests;
using HMS.Services.Services;

namespace HMS.Admin.API.Controllers;

public class BookingsController : MyCustomControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet("Lookups")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _bookingService.GetAll());
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int pageNumber, [FromQuery] int pageSize)
    {
        if (pageNumber < 1 || pageSize < 1) return BadRequest("Page number and page size must be positive integers.");
        if (pageSize > 20) return BadRequest("Page size cannot exceed 20.");
        return Ok(await _bookingService.PaginatedListAsync(pageNumber, pageSize));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request)
    {
        var response = await _bookingService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var response = await _bookingService.GetByIdAsync(id);
        return response == null ? NotFound() : Ok(response);
    }

    [HttpPost("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBookingRequest request)
    {
        var response = await _bookingService.UpdateAsync(id, request);
        return response == null ? NotFound() : Ok(response);
    }

    //[HttpDelete("{id}")]
    //public async Task<IActionResult> Delete(Guid id)
    //{
    //    var response = await _bookingService.DeleteAsync(id);
    //    return response == null ? NotFound() : Ok(response);
    //}
    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var response = await _bookingService.CancelAsync(id);
        return response == null ? NotFound() : Ok(response);
    }
}
