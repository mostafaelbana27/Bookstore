using Bookstore.DTOs.Orders;
using Bookstore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookstore.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool IsStaffOrAdmin => User.IsInRole("Staff") || User.IsInRole("Admin");

    // POST: api/orders (Customer: Checkout)
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutDto dto)
    {
        try
        {
            var order = await _orderService.CheckoutAsync(CurrentUserId, dto);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/orders (Customer: View own order history)
    [HttpGet]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyOrders()
    {
        var orders = await _orderService.GetCustomerOrdersAsync(CurrentUserId);
        return Ok(orders);
    }

    // GET: api/orders/{id} (Customer: own only; Staff/Admin: any)
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = IsStaffOrAdmin ? null : CurrentUserId;
        var order = await _orderService.GetOrderByIdAsync(id, userId);
        if (order == null) return NotFound(new { message = $"Order with ID {id} not found." });
        return Ok(order);
    }

    // POST: api/orders/{id}/cancel (Customer: cancel own order if Pending/Paid)
    [HttpPost("{id:int}/cancel")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            var success = await _orderService.CancelOrderAsync(id, CurrentUserId);
            if (!success) return NotFound(new { message = $"Order with ID {id} not found." });
            return Ok(new { message = "Order successfully cancelled and stock restored." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/orders/all (Staff, Admin: View all orders with filter & pagination)
    [HttpGet("all")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> GetAllOrders([FromQuery] OrderFilterQuery query)
    {
        var result = await _orderService.GetAllOrdersAsync(query);
        return Ok(result);
    }

    // PUT: api/orders/{id}/status (Staff, Admin: Update order status)
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        try
        {
            var order = await _orderService.UpdateOrderStatusAsync(id, dto.NewStatus);
            return Ok(order);
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
