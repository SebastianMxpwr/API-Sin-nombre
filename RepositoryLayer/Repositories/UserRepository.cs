using RepoDb;
using IRepositoryLayer.POCO_s;
using Microsoft.Data.SqlClient;
using IRepositoryLayer.IRepositories;
using Dapper;

namespace RepositoryLayer.Repositories
{
    public class UserRepository : BaseRepository<Users, SqlConnection>, IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(string connectionString) : base(connectionString)
        {
            _connectionString = connectionString;
        }



        public async Task<int> DeleteUser(string idUser)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var deleteUser = await connection.DeleteAsync<Users>(idUser);
                return deleteUser;
            }
        }

        public async Task<IEnumerable<Users>> GetAllUsers()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var users = await connection.QueryAllAsync<Users>();
                return users;
            }
        }

        public async Task<Users> GetUserById(string idUser)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var user = await connection.QueryAsync<Users>(u => u.IdUser == idUser);
                return user.FirstOrDefault();
            }
        }

        public async Task<string> InsertUser(Users user)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var idUser = await connection.InsertAsync<Users>(user);
                return idUser.ToString();
            }
        }

        public async Task<string> UpdateUser(Users user)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var updateUser = await connection.UpdateAsync<Users>(user,
                    fields: Field.From("IdUser", "UserName", "Name", "LastName", "Email", "ProfilePicture"));
                var userUpdated = await GetUserById(user.IdUser);

                return userUpdated.IdUser;
            }
        }
    }
}
