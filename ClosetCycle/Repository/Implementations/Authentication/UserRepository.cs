using ClosetCycle.Data;
using ClosetCycle.Models.Authentication;
using ClosetCycle.Repository.Interfaces.Authentication;
using SQLite;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Repository.Implementations.Authentication
{
    public class UserRepository : IUserRepository
    {
        private readonly SQLiteAsyncConnection _Connection;
        public UserRepository(DbConfig dbConfig)
        {
            _Connection = dbConfig.GetConnection();
        }
        public async Task<bool> AddUserAsync(User user)
        {
            var result = await _Connection.InsertAsync(user);
            return result > 0;
        }
        public async Task<User> GetUserAsync(string username)
        {
            return await _Connection.Table<User>().FirstOrDefaultAsync(u => u.Username == username);
        }
        public async Task<User> GetUserByIdAsync(int userId)
        {
            var user = await _Connection.Table<User>().FirstOrDefaultAsync(u => u.Id == userId);
            return user;
        }
        public async Task<User> GetLoggedInUserAsync()
        {
            var loggedInUser = await _Connection.Table<User>().FirstOrDefaultAsync(u => u.IsLoggedIn);
            return loggedInUser;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            var result = await _Connection.UpdateAsync(user);
            return result > 0;
        }

    }
}
