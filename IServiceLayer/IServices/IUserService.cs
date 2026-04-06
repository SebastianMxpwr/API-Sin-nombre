using IServiceLayer.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IServiceLayer.IServices
{
    public interface IUserService
    {
        Task <List<User>> GetAllUsers();
        Task<string> InsertUser(User user);
        Task<string> UpdateUser(User user);
        Task<int> DeleteUser(string idUser);
        Task<User> GetUserById(string idUser);
    }
}
