using Bookstore.DTOs.Common;
using Bookstore.DTOs.Orders;
using Bookstore.Models.Enums;

namespace Bookstore.Services.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CheckoutAsync(string userId, CheckoutDto dto);
    Task<IEnumerable<OrderDto>> GetCustomerOrdersAsync(string userId);
    Task<OrderDto?> GetOrderByIdAsync(int orderId, string? userId = null);
    Task<bool> CancelOrderAsync(int orderId, string userId);
    Task<PagedResult<OrderDto>> GetAllOrdersAsync(OrderFilterQuery query);
    Task<OrderDto> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus);
}
