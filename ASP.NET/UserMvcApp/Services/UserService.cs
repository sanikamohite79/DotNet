namespace UserMvcApp.Services;
using UserMvcApp.Models.Users;
using UserMvcApp.Repositories;

public  class UserService : IUserService
{
    private IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        this._repository = repository;
    }

    public async Task<List<User>> GetAllUsersAsync(User user)
    {
        List<User> users = new List<User>();
        users = await this._repository.GetAllUsersAsync(user);
        return users;
    }

    public async Task<bool> AddUserAsync(User user)
    {
        bool status = await this._repository.AddUserAsync(user);
        return status;
    }
}