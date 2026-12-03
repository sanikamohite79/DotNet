namespace UserMvcApp.Repositories;
using UserMvcApp.Models.Users;

public interface IUserRepository
{
    Task<List<User>> GetAllUsersAsync();

    Task<bool> AddUserAsync(User user);
}