using ClosetCycle.Data;
using ClosetCycle.Models.OrderModel;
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
    }
}
