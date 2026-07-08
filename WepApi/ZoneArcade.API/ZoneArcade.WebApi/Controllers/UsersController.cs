using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZoneArcade.BLL;
using ZoneArcade.DTO;

namespace ZoneArcade.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersBLL _usersBLL;

        public UsersController(IUsersBLL usersBLL)
        {
            _usersBLL = usersBLL;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_usersBLL.GetUsers());

        [HttpPost]
        public IActionResult Post(UserDTO user)
        {
            _usersBLL.AddUser(user);
            return Ok(new { message = "User created successfully" });
        }
        [HttpPost("login")]
        public IActionResult Login(UserDTO userDto)
        {
            var user = _usersBLL.GetUserByCredentials(
                userDto.Username,
                userDto.Password
            );

            if (user == null)
            {
                return Unauthorized("Invalid username or password");
            }

            return Ok(user);
        }
        [HttpPut]
        public IActionResult Put(UserDTO user)
        {
            _usersBLL.UpdateUser(user);
            return Ok("user updated correctly");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _usersBLL.DeleteUser(id);
            return Ok($"user  ID {id} deleted successfully");
        }
    }
}