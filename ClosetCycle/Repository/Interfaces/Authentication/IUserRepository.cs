using ClosetCycle.Models.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Repository.Interfaces.Authentication
{
    public interface IUserRepository
    {
        Task<bool> AddUserAsync(User user);
        Task<User> GetUserAsync(string username);
        Task<User> GetUserByIdAsync(int userId);
        Task<User> GetLoggedInUserAsync();
        Task<bool> UpdateUserAsync(User user);
        
    }
}
