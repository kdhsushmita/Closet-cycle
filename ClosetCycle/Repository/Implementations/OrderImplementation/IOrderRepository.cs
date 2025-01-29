using ClosetCycle.Models.OrderModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Repository.Implementations.OrderImplementation
{
    public interface IOrderRepository
    {
        Task<int> AddOrderAsync(Order order);
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId);
    }
}
