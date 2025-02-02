using ClosetCycle.Data;
using ClosetCycle.Models.OrderModel;
using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Implementations.OrderImplementation;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Repository.Interfaces.OrderInterface
{
    public class OrderRepository : IOrderRepository
    {
        private readonly SQLiteAsyncConnection _Connection;

        public OrderRepository(DbConfig dbConfig)
        {
            _Connection = dbConfig.GetConnection();
        }

        public async Task<int> AddOrderAsync(Order order)
        {
            return await _Connection.InsertAsync(order);
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId)
        {
            var orders = await _Connection.Table<Order>()
                .Where(o => o.SellerId == userId || o.BuyerId == userId)
                .ToListAsync();

            return orders;
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            var order = await _Connection.Table<Order>().FirstOrDefaultAsync(p => p.OrderId == orderId);
            return order;
        }
    }
}
