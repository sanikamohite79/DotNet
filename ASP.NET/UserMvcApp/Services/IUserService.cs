namespace UserMvcApp.Services;
using UserMvcApp.Models.Users;

public interface IUserService
{
    Task<List<User>> GetAllUsersAsync();

    Task<bool> AddUserAsync(User user);
}