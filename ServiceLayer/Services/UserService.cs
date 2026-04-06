using AutoMapper;
using IRepositoryLayer.IRepositories;
using IRepositoryLayer.POCO_s;
using IServiceLayer.DTOS;
using IServiceLayer.IServices;
using Microsoft.Extensions.Configuration;
using OperationalManagement.Logger;
using ServiceLayer.Exceptions;
using ServiceLayer.Middelwares;


namespace ServiceLayer.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILoggerManager _loggerManager;
        public UserService(IMapper mapper, IConfiguration configuration, ILoggerManager loggerManager, 
            IUserRepository userRepository) 
        {
            _mapper = mapper;
            _configuration = configuration;
            _loggerManager = loggerManager;
            _userRepository = userRepository;
        }

        public async Task<int> DeleteUser(string idUser)
        {
            try
            {
                if(!Guid.TryParse(idUser, out Guid idUserGuid))
                {
                    _loggerManager.LogError($"Invalid user id format: {idUser}");
                    throw new ArgumentException($"Invalid user id format: {idUser}");

                }

                var deleteResult = await _userRepository.DeleteUser(idUser);
                _loggerManager.LogInfo($"User Updated Succesfuly with the id {idUser}");

                return deleteResult;

            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"Error deleting user with id {idUser}: {ex.Message}");
                throw new BadRequestException($"Error deleting user with id {idUser}: {ex.Message}");
            }
        }

        public async Task<List<User>> GetAllUsers()
        {
            try
            {
                var allUsers = _mapper.Map<List<User>>(await _userRepository.GetAllUsers());
                return allUsers;
            }
            catch (Exception ex )
            {
                _loggerManager.LogError($"Error retrieving all the users", ex);
                throw new BadRequestException($"Error retrieving all the users, {ex.Message}");
            }
        }

        public async Task<User> GetUserById(string idUser)
        {
            try
            {
                if (!Guid.TryParse(idUser, out Guid idUserGuid))
                {
                    _loggerManager.LogError($"Invalid user id format: {idUser}");
                    throw new ArgumentException($"Invalid user id format: {idUser}");
                }

                var userFounded = await _userRepository.GetUserById(idUser);
                if (userFounded == null)
                {
                    _loggerManager.LogError($"User with id {idUser} not found");
                    throw new KeyNotFoundException($"User with id {idUser} not found");
                }
                return _mapper.Map<User>(userFounded);
            }
            catch (Exception ex)
            {

                _loggerManager.LogError($"Error retrieving user with id {idUser}", ex);
                throw new BadRequestException($"Error retrieving user with id {idUser}, {ex.Message}");
            }
        }

        public async Task<string> InsertUser(User user)
        {
            try
            {
                if (string.IsNullOrEmpty(user.Email))
                {
                    _loggerManager.LogWarn("Email is required for inserting a user");
                    throw new ArgumentException("Email is required for inserting a user");
                }

                if (string.IsNullOrEmpty(user.Password))
                {
                    _loggerManager.LogWarn("Password is required for inserting a user");
                    throw new ArgumentException("Password is required for inserting a user");
                }
                user.IdUser = Guid.NewGuid().ToString();
                user.Password = EncryptEncoder.Encrypt(user.Password);

                var userMappped = _mapper.Map<Users>(user);
                var insertResult = await _userRepository.InsertUser(userMappped);

                if(insertResult.Length == 0)
                {
                    _loggerManager.LogError("Insert nothing");
                    throw new ArgumentException("Insert nothing");
                } 

                _loggerManager.LogInfo($"User Inserted Succesfuly with the id {insertResult}");
                return user.IdUser;

            }
            catch (Exception ex)
            {

                _loggerManager.LogError($"Error inserting user with username {user.UserName}", ex);
                throw new BadRequestException($"Error inserting user with username {user.UserName}, {ex.Message}");
            }
        }

        public async Task<string> UpdateUser(User user)
        {
            try
            {
                var userFounded = await _userRepository.GetUserById(user.IdUser);
                if (userFounded == null)
                {
                   
                    _loggerManager.LogError($"User with id {user.IdUser} not found for update");
                    throw new KeyNotFoundException($"User with id {user.IdUser} not found for update");

                }
                else
                {
                    var userMappped = _mapper.Map<Users>(user);
                    var updateResult = await _userRepository.UpdateUser(userMappped);
                    _loggerManager.LogInfo($"User Updated Succesfuly with the id {updateResult}");

                    return updateResult;
                }
            }
            catch (Exception ex)
            {

               _loggerManager.LogError($"Error updating user with id {user.IdUser}", ex);
                throw new BadRequestException($"Error updating user with id {user.IdUser}, {ex.Message}");
            }
        }
    }
}
