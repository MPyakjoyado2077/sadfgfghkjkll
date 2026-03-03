using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IOrderService
{
    Task CreateOrderAsync(Order order);
    Task<List<Order>> GetAllOrderAsync();
    Task<int> GetByIdOrderAsync(int id);
    Task  DeleteOrderAsync(int id);
    Task<int> UpdateOrderAsync(Order order);
}
