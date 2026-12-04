namespace UserMvcApp.Controllers.Users;
using Microsoft.AspNetCore.Mvc;
using UserMvcApp.Services;
using UserMvcApp.Models.Users;

    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

    [HttpGet]
    public async Task<List<User>> GetAllUsers(User user)
        {
            List<User> users = new List<User>();
            users = await this._userService.GetAllUsersAsync(user);
            return users;
        }

    [HttpPost]
    public async Task<IActionResult> AddUser(User user)
        {
            bool status = await this._userService.AddUserAsync(user);
            if (status)
            {
                return Ok("User added successfully.");
            }
            else
            {
                return NotFound("Failed to add user.");
            }
        }    
  
    }