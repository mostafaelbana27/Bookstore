using Bookstore.DTOs.Books;
using Bookstore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublishersController : ControllerBase
{
    private readonly IPublisherService _publisherService;

    public PublishersController(IPublisherService publisherService)
    {
        _publisherService = publisherService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() 
    {
        var publishers = await _publisherService.GetAllAsync();
        return Ok(publishers);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var publisher = await _publisherService.GetByIdAsync(id);
        if (publisher == null) return NotFound(new { message = $"Publisher with ID {id} not found." });
        return Ok(publisher);
    }

    [HttpPost]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> Create([FromBody] CreatePublisherDto dto)
    {
        var created = await _publisherService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePublisherDto dto)
    {
        var updated = await _publisherService.UpdateAsync(id, dto);
        if (updated == null) return NotFound(new { message = $"Publisher with ID {id} not found." });
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _publisherService.DeleteAsync(id);
        if (!success) return NotFound(new { message = $"Publisher with ID {id} not found." });
        return NoContent();
    }
}
