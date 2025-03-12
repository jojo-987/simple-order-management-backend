using System.Collections.Generic;
using System.Threading.Tasks;
using simple_order_management_backend.Models;

namespace simple_order_management_backend.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetOrdersAsync();
        Task<Order> GetOrderByIdAsync(int id);
        Task<Order> CreateOrderAsync(Order order);
        Task<bool> DeleteOrderAsync(int id);
    }
}
