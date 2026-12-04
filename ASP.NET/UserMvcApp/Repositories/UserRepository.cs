namespace UserMvcApp.Repositories;
using UserMvcApp.Models.Users;
using UserMvcApp.Helpers;

public class UserRepository : IUserRepository
{
    string filepath = @"D:\TAP\DotNet\ASP.NET\UserMvcApp\Data\UserResister.json";

    public async Task<List<User>> GetAllUsersAsync(User user)
    {
        
        List<User> users = await Persistmanager.LoadAsync(filepath);
        Console.WriteLine("UserRepository GetAllUsers");
        return users;  
    }

    public async Task<bool> AddUserAsync(User user)
    {
        List<User> users = await Persistmanager.LoadAsync(filepath);
        users.Add(user);
        bool status = await Persistmanager.DumpAsync(filepath, users);
        return status;
    }
}