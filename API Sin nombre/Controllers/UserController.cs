using AutoMapper;
using IServiceLayer.DTOS;
using IServiceLayer.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationalManagement.Models;
using OperationalManagement.ViewModels.User;

namespace API_Sin_nombre.Controllers
{
    public class UserController : ApiController
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public UserController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        [HttpGet("getAllUsers")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllUsers()
        {
            return Ok(ApiResult<List<UserViewModel>>.Success(_mapper.Map<List<UserViewModel>>(await _userService.GetAllUsers())));

        }
        
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetUserById(string idUser)
        {
            return Ok(ApiResult<UserViewModel>.Success(_mapper.Map<UserViewModel>(await _userService.GetUserById(idUser))));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> CreateUser(CreateUserViewModel user)
        {

            return Ok(ApiResult<string>.Success(await _userService.InsertUser(_mapper.Map<User>(user))));
        }

        [HttpPut]
        [AllowAnonymous]
        public async Task<IActionResult> UpadteUser(UpdateUserViewModel user)
        {

            return Ok(ApiResult<string>.Success(await _userService.UpdateUser(_mapper.Map<User>(user))));
        }

        [HttpDelete]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteUser(string idUser)
        {

            return Ok(ApiResult<int>.Success(await _userService.DeleteUser(idUser)));
        }
    }
}
