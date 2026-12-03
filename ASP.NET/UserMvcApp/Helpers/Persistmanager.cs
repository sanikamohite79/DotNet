namespace UserMvcApp.Helpers;
using UserMvcApp.Models.Users;
using System.Text.Json;
using System.Collections.Generic;

public class Persistmanager
{

    public static async Task<List<User>> LoadAsync(string filePath)
    {
        List<User> users = new List<User>();
        if (File.Exists(filePath))
        {
            string json = await File.ReadAllTextAsync(filePath);
            users = JsonSerializer.Deserialize<List<User>>(json)?? new List<User>();
        }
        return users;
    }

    public static async Task<bool> DumpAsync(string filePath, List<User> users)
    {
        try
        {
            string json = JsonSerializer.Serialize(
                users,
                new JsonSerializerOptions { WriteIndented = true }
            );

            string? directory = Path.GetDirectoryName(filePath);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            await File.WriteAllTextAsync(filePath, json);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error dumping data: {ex.Message}");
            return false;
        }
    }
}