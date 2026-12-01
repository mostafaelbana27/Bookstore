using Bookstore.DTOs.Books;
using Bookstore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookstore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // GET: api/books
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] BookFilterQuery query)
    {
        var result = await _bookService.GetBooksAsync(query);
        return Ok(result);
    }

    // GET: api/books/{id}
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null) return NotFound(new { message = $"Book with ID {id} not found." });
        return Ok(book);
    }

    // POST: api/books
    [HttpPost]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
    {
        try
        {
            var created = await _bookService.CreateBookAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/books/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBookDto dto)
    {
        try
        {
            var updated = await _bookService.UpdateBookAsync(id, dto);
            if (updated == null) return NotFound(new { message = $"Book with ID {id} not found." });
            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/books/{id} (Soft delete)
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _bookService.SoftDeleteBookAsync(id);
        if (!success) return NotFound(new { message = $"Book with ID {id} not found." });
        return NoContent();
    }

    // POST: api/books/{id}/cover
    [HttpPost("{id:int}/cover")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> UploadCover(int id, IFormFile file)
    {
        try
        {
            var url = await _bookService.UploadCoverImageAsync(id, file);
            return Ok(new { coverImageUrl = url });
        }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/books/{id}/reviews
    [HttpPost("{id:int}/reviews")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> AddReview(int id, [FromBody] CreateReviewDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        try
        {
            var review = await _bookService.AddReviewAsync(id, userId, dto);
            return Ok(review);
        }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
