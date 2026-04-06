using IRepositoryLayer.POCO_s;

namespace IRepositoryLayer.IRepositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<Users>> GetAllUsers();
        Task<string> InsertUser(Users user);
        Task<string> UpdateUser(Users user);
        Task<int> DeleteUser(string idUser);
        Task<Users> GetUserById(string idUser);
    }
}
